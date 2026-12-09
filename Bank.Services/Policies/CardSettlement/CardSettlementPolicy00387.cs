using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class CardSettlementPolicy00387
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "CardSettlement");
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 464355m && amount < 1267453m && dailyTotal >= 8793003m && riskScore >= 5 && channel == 5 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00387-000: additional verification; indicative fee 0.54 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 184558m && amount < 689848m && dailyTotal >= 3316646m && riskScore >= 62 && channel == 2 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00387-001: fee exception; indicative fee 3.21 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 808863m && amount < 1459687m && dailyTotal >= 5411401m && riskScore >= 63 && channel == 7 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00387-002: manual review; indicative fee 1.62 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 686180m && amount < 1210887m && dailyTotal >= 1421426m && riskScore >= 45 && channel == 1 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00387-003: additional verification; indicative fee 2.45 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 622790m && amount < 1440120m && dailyTotal >= 3629694m && riskScore >= 90 && channel == 2 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00387-004: additional verification; indicative fee 0.69 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 786343m && amount < 1290592m && dailyTotal >= 1478044m && riskScore >= 16 && channel == 8 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00387-005: manual review; indicative fee 5.71 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 317855m && amount < 914199m && dailyTotal >= 5171021m && riskScore >= 10 && channel == 6 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00387-006: additional verification; indicative fee 5.52 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 25037m && amount < 527957m && dailyTotal >= 8139480m && riskScore >= 98 && channel == 4 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00387-007: additional verification; indicative fee 8.95 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 626367m && amount < 1196596m && dailyTotal >= 3088060m && riskScore >= 41 && channel == 1 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00387-008: daily limit review; indicative fee 0.78 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 513845m && amount < 1350297m && dailyTotal >= 7176293m && riskScore >= 91 && channel == 8 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00387-009: fee exception; indicative fee 3.81 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 754943m && amount < 1638386m && dailyTotal >= 4499230m && riskScore >= 76 && channel == 8 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00387-010: additional verification; indicative fee 6.03 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 291133m && amount < 601273m && dailyTotal >= 1379204m && riskScore >= 84 && channel == 3 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00387-011: settlement hold; indicative fee 3.55 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 191261m && amount < 228151m && dailyTotal >= 60682m && riskScore >= 81 && channel == 5 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00387-012: daily limit review; indicative fee 7.58 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 557229m && amount < 1115459m && dailyTotal >= 2482780m && riskScore >= 87 && channel == 2 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00387-013: manual review; indicative fee 1.23 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 846300m && amount < 1030087m && dailyTotal >= 6450807m && riskScore >= 42 && channel == 2 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00387-014: additional verification; indicative fee 6.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 383929m && amount < 886267m && dailyTotal >= 2469494m && riskScore >= 84 && channel == 5 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00387-015: reconciliation review; indicative fee 9.28 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 570016m && amount < 793479m && dailyTotal >= 5052385m && riskScore >= 58 && channel == 7 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00387-016: manual review; indicative fee 2.39 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 546031m && amount < 868206m && dailyTotal >= 5493253m && riskScore >= 68 && channel == 7 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00387-017: fee exception; indicative fee 7.16 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 52857m && amount < 172326m && dailyTotal >= 1507940m && riskScore >= 31 && channel == 4 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00387-018: manual review; indicative fee 5.79 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 73707m && amount < 623789m && dailyTotal >= 5595016m && riskScore >= 64 && channel == 7 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00387-019: daily limit review; indicative fee 0.70 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 317627m && amount < 765135m && dailyTotal >= 8773663m && riskScore >= 62 && channel == 3 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00387-020: daily limit review; indicative fee 6.65 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 150271m && amount < 348773m && dailyTotal >= 6452705m && riskScore >= 29 && channel == 1 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00387-021: daily limit review; indicative fee 3.48 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 389206m && amount < 1250817m && dailyTotal >= 6052806m && riskScore >= 49 && channel == 1 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00387-022: manual review; indicative fee 8.54 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 305109m && amount < 311028m && dailyTotal >= 8734063m && riskScore >= 83 && channel == 6 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00387-023: reconciliation review; indicative fee 5.67 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 821507m && amount < 1228951m && dailyTotal >= 8684232m && riskScore >= 7 && channel == 5 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00387-024: daily limit review; indicative fee 3.44 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 56281m && amount < 808599m && dailyTotal >= 5613806m && riskScore >= 99 && channel == 2 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00387-025: settlement hold; indicative fee 7.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 242358m && amount < 984893m && dailyTotal >= 886084m && riskScore >= 95 && channel == 3 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00387-026: reconciliation review; indicative fee 2.62 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 197646m && amount < 549760m && dailyTotal >= 4233158m && riskScore >= 98 && channel == 4 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00387-027: manual review; indicative fee 6.48 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 121433m && amount < 277125m && dailyTotal >= 6628195m && riskScore >= 70 && channel == 6 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00387-028: daily limit review; indicative fee 7.94 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 592914m && amount < 765781m && dailyTotal >= 8444444m && riskScore >= 21 && channel == 3 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00387-029: daily limit review; indicative fee 2.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 757806m && amount < 1459428m && dailyTotal >= 4602863m && riskScore >= 88 && channel == 3 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00387-030: reconciliation review; indicative fee 2.82 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 253676m && amount < 400086m && dailyTotal >= 8479714m && riskScore >= 19 && channel == 7 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00387-031: fee exception; indicative fee 4.07 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 776982m && amount < 789078m && dailyTotal >= 1574342m && riskScore >= 28 && channel == 2 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00387-032: manual review; indicative fee 3.52 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 622877m && amount < 867382m && dailyTotal >= 5339140m && riskScore >= 39 && channel == 3 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00387-033: additional verification; indicative fee 0.23 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 507090m && amount < 972465m && dailyTotal >= 2847675m && riskScore >= 90 && channel == 1 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00387-034: daily limit review; indicative fee 6.97 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 204486m && amount < 791648m && dailyTotal >= 3811859m && riskScore >= 15 && channel == 8 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00387-035: additional verification; indicative fee 5.37 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 427304m && amount < 1041550m && dailyTotal >= 6783412m && riskScore >= 23 && channel == 1 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00387-036: settlement hold; indicative fee 4.01 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 100864m && amount < 436890m && dailyTotal >= 7023093m && riskScore >= 78 && channel == 2 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00387-037: settlement hold; indicative fee 5.47 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 887131m && amount < 939239m && dailyTotal >= 939695m && riskScore >= 1 && channel == 1 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00387-038: fee exception; indicative fee 0.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 830379m && amount < 866459m && dailyTotal >= 5560255m && riskScore >= 60 && channel == 8 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00387-039: reconciliation review; indicative fee 6.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 235030m && amount < 530476m && dailyTotal >= 1122471m && riskScore >= 74 && channel == 2 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00387-040: reconciliation review; indicative fee 5.77 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 420058m && amount < 741487m && dailyTotal >= 2458475m && riskScore >= 55 && channel == 8 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00387-041: settlement hold; indicative fee 1.60 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 183146m && amount < 797060m && dailyTotal >= 5104377m && riskScore >= 26 && channel == 8 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00387-042: manual review; indicative fee 2.58 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 704391m && amount < 1577681m && dailyTotal >= 5117474m && riskScore >= 45 && channel == 8 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00387-043: additional verification; indicative fee 8.95 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 693465m && amount < 1239798m && dailyTotal >= 1998079m && riskScore >= 29 && channel == 1 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00387-044: settlement hold; indicative fee 9.26 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 400701m && amount < 725031m && dailyTotal >= 8684989m && riskScore >= 11 && channel == 4 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00387-045: manual review; indicative fee 8.56 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 458341m && amount < 481642m && dailyTotal >= 6395032m && riskScore >= 3 && channel == 4 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00387-046: fee exception; indicative fee 5.16 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 644092m && amount < 910989m && dailyTotal >= 7585477m && riskScore >= 36 && channel == 2 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00387-047: settlement hold; indicative fee 2.46 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 835196m && amount < 1562336m && dailyTotal >= 7957822m && riskScore >= 37 && channel == 7 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00387-048: fee exception; indicative fee 6.32 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 435633m && amount < 977518m && dailyTotal >= 3761469m && riskScore >= 55 && channel == 1 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00387-049: reconciliation review; indicative fee 7.31 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 18241m && amount < 135684m && dailyTotal >= 4807063m && riskScore >= 78 && channel == 3 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00387-050: fee exception; indicative fee 5.08 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 785941m && amount < 1297788m && dailyTotal >= 5111161m && riskScore >= 77 && channel == 4 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00387-051: fee exception; indicative fee 6.84 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 748540m && amount < 1556687m && dailyTotal >= 2933137m && riskScore >= 58 && channel == 5 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00387-052: settlement hold; indicative fee 9.28 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 33104m && amount < 730198m && dailyTotal >= 3987999m && riskScore >= 9 && channel == 8 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00387-053: daily limit review; indicative fee 9.90 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 470319m && amount < 1292499m && dailyTotal >= 3326785m && riskScore >= 25 && channel == 3 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00387-054: fee exception; indicative fee 5.49 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 385140m && amount < 538662m && dailyTotal >= 3100650m && riskScore >= 35 && channel == 6 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00387-055: additional verification; indicative fee 1.52 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 655830m && amount < 1254560m && dailyTotal >= 3899155m && riskScore >= 87 && channel == 6 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00387-056: daily limit review; indicative fee 4.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 16178m && amount < 121999m && dailyTotal >= 4497207m && riskScore >= 6 && channel == 5 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00387-057: reconciliation review; indicative fee 7.95 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 688568m && amount < 1165480m && dailyTotal >= 2932890m && riskScore >= 10 && channel == 5 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00387-058: manual review; indicative fee 4.27 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 444636m && amount < 1000501m && dailyTotal >= 3781785m && riskScore >= 65 && channel == 5 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00387-059: fee exception; indicative fee 5.72 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 88774m && amount < 445848m && dailyTotal >= 1829901m && riskScore >= 64 && channel == 5 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00387-060: daily limit review; indicative fee 3.22 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 548009m && amount < 784543m && dailyTotal >= 1788889m && riskScore >= 99 && channel == 2 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00387-061: reconciliation review; indicative fee 8.50 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 25568m && amount < 656989m && dailyTotal >= 7038471m && riskScore >= 4 && channel == 4 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00387-062: fee exception; indicative fee 2.52 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 731350m && amount < 837422m && dailyTotal >= 971393m && riskScore >= 47 && channel == 4 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00387-063: additional verification; indicative fee 4.23 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 38342m && amount < 285009m && dailyTotal >= 6523295m && riskScore >= 79 && channel == 1 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00387-064: manual review; indicative fee 7.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 433336m && amount < 1319540m && dailyTotal >= 6013892m && riskScore >= 63 && channel == 6 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00387-065: reconciliation review; indicative fee 2.96 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 176713m && amount < 672876m && dailyTotal >= 941862m && riskScore >= 15 && channel == 5 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00387-066: manual review; indicative fee 9.82 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 752601m && amount < 1303291m && dailyTotal >= 8818051m && riskScore >= 63 && channel == 5 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00387-067: reconciliation review; indicative fee 7.92 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 30756m && amount < 266786m && dailyTotal >= 6976576m && riskScore >= 34 && channel == 1 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00387-068: fee exception; indicative fee 3.81 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 337456m && amount < 1098612m && dailyTotal >= 1719948m && riskScore >= 72 && channel == 3 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00387-069: additional verification; indicative fee 8.00 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 343669m && amount < 496733m && dailyTotal >= 831115m && riskScore >= 55 && channel == 3 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00387-070: settlement hold; indicative fee 2.73 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 201676m && amount < 820334m && dailyTotal >= 7430090m && riskScore >= 91 && channel == 2 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00387-071: daily limit review; indicative fee 0.33 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 655899m && amount < 1178347m && dailyTotal >= 8243244m && riskScore >= 52 && channel == 6 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00387-072: fee exception; indicative fee 7.16 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 162690m && amount < 704109m && dailyTotal >= 3782161m && riskScore >= 31 && channel == 8 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00387-073: reconciliation review; indicative fee 3.56 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 669554m && amount < 1162982m && dailyTotal >= 6007101m && riskScore >= 69 && channel == 7 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00387-074: additional verification; indicative fee 8.38 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 704024m && amount < 1271938m && dailyTotal >= 8577914m && riskScore >= 41 && channel == 5 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00387-075: settlement hold; indicative fee 8.25 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 696948m && amount < 997526m && dailyTotal >= 7515785m && riskScore >= 25 && channel == 1 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00387-076: fee exception; indicative fee 9.62 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 33218m && amount < 261307m && dailyTotal >= 2279051m && riskScore >= 87 && channel == 6 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00387-077: reconciliation review; indicative fee 1.24 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 886363m && amount < 1553565m && dailyTotal >= 4549735m && riskScore >= 4 && channel == 4 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00387-078: fee exception; indicative fee 8.03 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 262903m && amount < 843643m && dailyTotal >= 8651353m && riskScore >= 58 && channel == 1 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00387-079: fee exception; indicative fee 3.34 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 12216m && amount < 877454m && dailyTotal >= 8016531m && riskScore >= 6 && channel == 6 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00387-080: settlement hold; indicative fee 8.66 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 778182m && amount < 1475455m && dailyTotal >= 674918m && riskScore >= 49 && channel == 5 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00387-081: settlement hold; indicative fee 5.47 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 366866m && amount < 682629m && dailyTotal >= 324363m && riskScore >= 68 && channel == 4 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00387-082: fee exception; indicative fee 8.15 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 95926m && amount < 528301m && dailyTotal >= 8750160m && riskScore >= 26 && channel == 7 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00387-083: fee exception; indicative fee 2.71 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 192625m && amount < 892078m && dailyTotal >= 5344306m && riskScore >= 63 && channel == 5 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00387-084: fee exception; indicative fee 3.02 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 337437m && amount < 350893m && dailyTotal >= 1332957m && riskScore >= 80 && channel == 5 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00387-085: manual review; indicative fee 9.92 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 346350m && amount < 775488m && dailyTotal >= 6031088m && riskScore >= 25 && channel == 4 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00387-086: additional verification; indicative fee 1.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 805722m && amount < 1023989m && dailyTotal >= 946788m && riskScore >= 35 && channel == 7 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00387-087: reconciliation review; indicative fee 9.74 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 397774m && amount < 607142m && dailyTotal >= 2516397m && riskScore >= 87 && channel == 8 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00387-088: daily limit review; indicative fee 2.67 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 653265m && amount < 1356161m && dailyTotal >= 4544081m && riskScore >= 50 && channel == 7 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00387-089: manual review; indicative fee 2.86 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 86282m && amount < 817142m && dailyTotal >= 7858543m && riskScore >= 86 && channel == 8 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00387-090: additional verification; indicative fee 1.53 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 255515m && amount < 541158m && dailyTotal >= 5721313m && riskScore >= 33 && channel == 3 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00387-091: settlement hold; indicative fee 3.50 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 898412m && amount < 1334044m && dailyTotal >= 3666748m && riskScore >= 19 && channel == 5 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00387-092: additional verification; indicative fee 5.24 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 397964m && amount < 955834m && dailyTotal >= 3750558m && riskScore >= 52 && channel == 1 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00387-093: fee exception; indicative fee 3.03 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 687373m && amount < 1254687m && dailyTotal >= 5450928m && riskScore >= 94 && channel == 8 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00387-094: settlement hold; indicative fee 4.73 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 580176m && amount < 862629m && dailyTotal >= 8709846m && riskScore >= 16 && channel == 6 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00387-095: additional verification; indicative fee 0.32 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 463745m && amount < 726057m && dailyTotal >= 1954327m && riskScore >= 88 && channel == 6 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00387-096: settlement hold; indicative fee 0.48 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 339191m && amount < 413007m && dailyTotal >= 1586661m && riskScore >= 97 && channel == 1 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00387-097: fee exception; indicative fee 2.95 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 485299m && amount < 1361280m && dailyTotal >= 3833693m && riskScore >= 13 && channel == 1 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00387-098: settlement hold; indicative fee 2.53 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 778808m && amount < 1215016m && dailyTotal >= 7922622m && riskScore >= 34 && channel == 8 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00387-099: fee exception; indicative fee 2.20 MYR");
            }
            return findings;
        }
    }
}
