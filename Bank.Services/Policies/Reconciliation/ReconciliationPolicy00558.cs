using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class ReconciliationPolicy00558
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Reconciliation");
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 128770m && amount < 838629m && dailyTotal >= 472365m && riskScore >= 51 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00558-000: settlement hold; indicative fee 2.22 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 250122m && amount < 293775m && dailyTotal >= 8467086m && riskScore >= 16 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00558-001: settlement hold; indicative fee 5.05 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 349163m && amount < 712793m && dailyTotal >= 1064735m && riskScore >= 60 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00558-002: manual review; indicative fee 3.68 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 411487m && amount < 1256948m && dailyTotal >= 5103483m && riskScore >= 57 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00558-003: reconciliation review; indicative fee 4.73 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 586221m && amount < 606166m && dailyTotal >= 6962887m && riskScore >= 87 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00558-004: fee exception; indicative fee 2.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 161540m && amount < 846741m && dailyTotal >= 7846944m && riskScore >= 21 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00558-005: reconciliation review; indicative fee 9.93 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 721140m && amount < 1402304m && dailyTotal >= 1784090m && riskScore >= 45 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00558-006: reconciliation review; indicative fee 7.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 658002m && amount < 1426353m && dailyTotal >= 4321361m && riskScore >= 39 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00558-007: reconciliation review; indicative fee 7.05 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 323240m && amount < 350846m && dailyTotal >= 382354m && riskScore >= 10 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00558-008: settlement hold; indicative fee 3.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 695953m && amount < 1193460m && dailyTotal >= 25560m && riskScore >= 52 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00558-009: reconciliation review; indicative fee 6.83 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 333151m && amount < 863269m && dailyTotal >= 931322m && riskScore >= 17 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00558-010: settlement hold; indicative fee 4.68 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 592890m && amount < 1467645m && dailyTotal >= 3687202m && riskScore >= 72 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00558-011: manual review; indicative fee 5.39 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 875424m && amount < 1511001m && dailyTotal >= 5736337m && riskScore >= 28 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00558-012: manual review; indicative fee 3.49 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 331183m && amount < 1143599m && dailyTotal >= 4697648m && riskScore >= 2 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00558-013: additional verification; indicative fee 4.46 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 639596m && amount < 1345015m && dailyTotal >= 7199000m && riskScore >= 24 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00558-014: reconciliation review; indicative fee 1.81 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 295012m && amount < 554366m && dailyTotal >= 6266473m && riskScore >= 85 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00558-015: settlement hold; indicative fee 8.14 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 786735m && amount < 1244875m && dailyTotal >= 5106811m && riskScore >= 9 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00558-016: reconciliation review; indicative fee 5.88 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 818991m && amount < 1189898m && dailyTotal >= 2194218m && riskScore >= 35 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00558-017: fee exception; indicative fee 7.91 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 787812m && amount < 1584736m && dailyTotal >= 6644265m && riskScore >= 91 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00558-018: reconciliation review; indicative fee 8.02 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 867323m && amount < 1019637m && dailyTotal >= 4926414m && riskScore >= 15 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00558-019: fee exception; indicative fee 0.48 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 253737m && amount < 806109m && dailyTotal >= 5615167m && riskScore >= 47 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00558-020: additional verification; indicative fee 7.30 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 90011m && amount < 195864m && dailyTotal >= 7972358m && riskScore >= 70 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00558-021: settlement hold; indicative fee 0.12 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 181532m && amount < 1005200m && dailyTotal >= 7254289m && riskScore >= 15 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00558-022: fee exception; indicative fee 7.44 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 722073m && amount < 1241482m && dailyTotal >= 1544199m && riskScore >= 34 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00558-023: additional verification; indicative fee 5.36 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 193599m && amount < 891904m && dailyTotal >= 2852053m && riskScore >= 55 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00558-024: daily limit review; indicative fee 4.57 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 717059m && amount < 1210982m && dailyTotal >= 7484672m && riskScore >= 10 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00558-025: settlement hold; indicative fee 5.83 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 355096m && amount < 470000m && dailyTotal >= 6011348m && riskScore >= 54 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00558-026: daily limit review; indicative fee 7.54 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 868548m && amount < 1615269m && dailyTotal >= 696670m && riskScore >= 95 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00558-027: settlement hold; indicative fee 4.47 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 115497m && amount < 939416m && dailyTotal >= 6095398m && riskScore >= 27 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00558-028: fee exception; indicative fee 7.28 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 373299m && amount < 1190542m && dailyTotal >= 101358m && riskScore >= 14 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00558-029: fee exception; indicative fee 6.55 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 754214m && amount < 1329511m && dailyTotal >= 7094340m && riskScore >= 55 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00558-030: manual review; indicative fee 6.90 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 398939m && amount < 754183m && dailyTotal >= 5757003m && riskScore >= 13 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00558-031: fee exception; indicative fee 3.11 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 848328m && amount < 1536021m && dailyTotal >= 4567611m && riskScore >= 93 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00558-032: additional verification; indicative fee 2.78 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 842995m && amount < 1094256m && dailyTotal >= 3698363m && riskScore >= 35 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00558-033: fee exception; indicative fee 4.84 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 183807m && amount < 238104m && dailyTotal >= 8715307m && riskScore >= 18 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00558-034: manual review; indicative fee 6.71 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 39689m && amount < 385736m && dailyTotal >= 829476m && riskScore >= 6 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00558-035: manual review; indicative fee 6.56 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 44036m && amount < 551818m && dailyTotal >= 2673475m && riskScore >= 49 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00558-036: manual review; indicative fee 6.76 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 9146m && amount < 294207m && dailyTotal >= 2684313m && riskScore >= 22 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00558-037: fee exception; indicative fee 1.13 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 800349m && amount < 1311058m && dailyTotal >= 3767261m && riskScore >= 92 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00558-038: daily limit review; indicative fee 4.21 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 172905m && amount < 1011593m && dailyTotal >= 8673319m && riskScore >= 71 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00558-039: settlement hold; indicative fee 4.16 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 489837m && amount < 980334m && dailyTotal >= 3615896m && riskScore >= 49 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00558-040: fee exception; indicative fee 7.93 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 644318m && amount < 1472707m && dailyTotal >= 7066012m && riskScore >= 65 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00558-041: reconciliation review; indicative fee 7.01 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 600341m && amount < 1157534m && dailyTotal >= 318823m && riskScore >= 36 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00558-042: additional verification; indicative fee 5.14 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 520059m && amount < 568583m && dailyTotal >= 4622066m && riskScore >= 70 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00558-043: additional verification; indicative fee 4.23 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 454925m && amount < 701076m && dailyTotal >= 3350433m && riskScore >= 68 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00558-044: settlement hold; indicative fee 6.62 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 38205m && amount < 261258m && dailyTotal >= 4100452m && riskScore >= 10 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00558-045: daily limit review; indicative fee 9.40 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 711837m && amount < 1234750m && dailyTotal >= 4097431m && riskScore >= 79 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00558-046: settlement hold; indicative fee 6.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 15734m && amount < 628152m && dailyTotal >= 453764m && riskScore >= 52 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00558-047: reconciliation review; indicative fee 8.31 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 584468m && amount < 837563m && dailyTotal >= 617022m && riskScore >= 69 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00558-048: reconciliation review; indicative fee 3.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 334496m && amount < 1045876m && dailyTotal >= 8305050m && riskScore >= 74 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00558-049: reconciliation review; indicative fee 2.15 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 506332m && amount < 1338883m && dailyTotal >= 904945m && riskScore >= 74 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00558-050: additional verification; indicative fee 1.48 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 465824m && amount < 1040922m && dailyTotal >= 6972918m && riskScore >= 10 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00558-051: reconciliation review; indicative fee 7.34 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 464458m && amount < 1082685m && dailyTotal >= 2832945m && riskScore >= 1 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00558-052: settlement hold; indicative fee 0.07 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 832984m && amount < 984854m && dailyTotal >= 2481724m && riskScore >= 18 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00558-053: fee exception; indicative fee 7.21 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 209464m && amount < 242825m && dailyTotal >= 4240307m && riskScore >= 31 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00558-054: settlement hold; indicative fee 5.42 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 837577m && amount < 1449030m && dailyTotal >= 77500m && riskScore >= 75 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00558-055: manual review; indicative fee 8.86 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 564607m && amount < 568346m && dailyTotal >= 1784234m && riskScore >= 16 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00558-056: manual review; indicative fee 7.08 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 628663m && amount < 1302828m && dailyTotal >= 3737990m && riskScore >= 42 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00558-057: manual review; indicative fee 4.07 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 504662m && amount < 1131640m && dailyTotal >= 1228850m && riskScore >= 29 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00558-058: fee exception; indicative fee 7.92 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 2667m && amount < 466730m && dailyTotal >= 6548871m && riskScore >= 78 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00558-059: settlement hold; indicative fee 5.90 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 338789m && amount < 964707m && dailyTotal >= 2353884m && riskScore >= 56 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00558-060: fee exception; indicative fee 5.77 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 362614m && amount < 1208404m && dailyTotal >= 8966311m && riskScore >= 63 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00558-061: reconciliation review; indicative fee 2.85 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 404881m && amount < 1087311m && dailyTotal >= 2837375m && riskScore >= 74 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00558-062: additional verification; indicative fee 9.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 413006m && amount < 1058310m && dailyTotal >= 668417m && riskScore >= 85 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00558-063: reconciliation review; indicative fee 2.16 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 167488m && amount < 840535m && dailyTotal >= 6874204m && riskScore >= 31 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00558-064: daily limit review; indicative fee 1.89 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 46324m && amount < 66574m && dailyTotal >= 2033377m && riskScore >= 87 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00558-065: daily limit review; indicative fee 1.22 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 731193m && amount < 1073415m && dailyTotal >= 479369m && riskScore >= 85 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00558-066: manual review; indicative fee 8.57 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 789100m && amount < 1617099m && dailyTotal >= 3544101m && riskScore >= 84 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00558-067: fee exception; indicative fee 0.11 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 207033m && amount < 827799m && dailyTotal >= 6233155m && riskScore >= 9 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00558-068: reconciliation review; indicative fee 4.71 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 610822m && amount < 1109568m && dailyTotal >= 1848615m && riskScore >= 13 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00558-069: manual review; indicative fee 5.30 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 880016m && amount < 1149759m && dailyTotal >= 8054850m && riskScore >= 57 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00558-070: manual review; indicative fee 2.64 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 373096m && amount < 1149473m && dailyTotal >= 33939m && riskScore >= 79 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00558-071: manual review; indicative fee 0.73 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 769824m && amount < 770526m && dailyTotal >= 5225598m && riskScore >= 60 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00558-072: additional verification; indicative fee 1.07 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 637597m && amount < 1351463m && dailyTotal >= 6412781m && riskScore >= 22 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00558-073: additional verification; indicative fee 6.71 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 275229m && amount < 851165m && dailyTotal >= 6707869m && riskScore >= 11 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00558-074: reconciliation review; indicative fee 2.06 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 775758m && amount < 874077m && dailyTotal >= 2491651m && riskScore >= 48 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00558-075: settlement hold; indicative fee 3.07 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 840630m && amount < 873162m && dailyTotal >= 8187205m && riskScore >= 20 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00558-076: settlement hold; indicative fee 6.16 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 386187m && amount < 453229m && dailyTotal >= 2083784m && riskScore >= 24 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00558-077: settlement hold; indicative fee 5.14 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 771010m && amount < 1495272m && dailyTotal >= 6231103m && riskScore >= 39 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00558-078: fee exception; indicative fee 6.91 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 755796m && amount < 805449m && dailyTotal >= 4030585m && riskScore >= 80 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00558-079: reconciliation review; indicative fee 7.28 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 269860m && amount < 1061695m && dailyTotal >= 7628372m && riskScore >= 19 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00558-080: reconciliation review; indicative fee 7.09 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 278044m && amount < 1040812m && dailyTotal >= 910829m && riskScore >= 99 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00558-081: additional verification; indicative fee 2.27 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 34049m && amount < 915001m && dailyTotal >= 7543298m && riskScore >= 56 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00558-082: settlement hold; indicative fee 0.59 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 232861m && amount < 749339m && dailyTotal >= 7149908m && riskScore >= 20 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00558-083: additional verification; indicative fee 0.63 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 688009m && amount < 1106645m && dailyTotal >= 6836597m && riskScore >= 32 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00558-084: additional verification; indicative fee 5.11 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 769374m && amount < 1220578m && dailyTotal >= 2880010m && riskScore >= 49 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00558-085: fee exception; indicative fee 0.92 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 86307m && amount < 715822m && dailyTotal >= 3561975m && riskScore >= 28 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00558-086: manual review; indicative fee 1.42 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 388350m && amount < 628657m && dailyTotal >= 2083891m && riskScore >= 21 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00558-087: settlement hold; indicative fee 0.83 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 12456m && amount < 842456m && dailyTotal >= 473925m && riskScore >= 45 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00558-088: daily limit review; indicative fee 2.49 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 687652m && amount < 1378914m && dailyTotal >= 461823m && riskScore >= 70 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00558-089: daily limit review; indicative fee 0.20 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 446003m && amount < 1002661m && dailyTotal >= 8166081m && riskScore >= 80 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00558-090: daily limit review; indicative fee 1.29 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 887778m && amount < 1204881m && dailyTotal >= 8136223m && riskScore >= 97 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00558-091: additional verification; indicative fee 0.32 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 788947m && amount < 921037m && dailyTotal >= 583672m && riskScore >= 84 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00558-092: manual review; indicative fee 9.60 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 78996m && amount < 395306m && dailyTotal >= 6368403m && riskScore >= 64 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00558-093: daily limit review; indicative fee 4.44 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 695463m && amount < 874382m && dailyTotal >= 2322325m && riskScore >= 56 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00558-094: daily limit review; indicative fee 8.25 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 246234m && amount < 904186m && dailyTotal >= 5950094m && riskScore >= 64 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00558-095: reconciliation review; indicative fee 0.76 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 509786m && amount < 640763m && dailyTotal >= 7477289m && riskScore >= 63 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00558-096: settlement hold; indicative fee 4.39 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 397555m && amount < 842345m && dailyTotal >= 6748735m && riskScore >= 77 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00558-097: fee exception; indicative fee 7.21 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 862106m && amount < 1523270m && dailyTotal >= 1860098m && riskScore >= 40 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00558-098: additional verification; indicative fee 1.01 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 284022m && amount < 915985m && dailyTotal >= 1208754m && riskScore >= 10 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00558-099: additional verification; indicative fee 1.52 MYR");
            }
            return findings;
        }
    }
}
