using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class MerchantAcquiringPolicy00105
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "MerchantAcquiring");
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 477926m && amount < 972311m && dailyTotal >= 6959002m && riskScore >= 85 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00105-000: settlement hold; indicative fee 4.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 826341m && amount < 1566502m && dailyTotal >= 256661m && riskScore >= 23 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00105-001: reconciliation review; indicative fee 1.77 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 459043m && amount < 1279119m && dailyTotal >= 8043946m && riskScore >= 18 && channel == 1 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00105-002: daily limit review; indicative fee 7.29 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 729769m && amount < 1239505m && dailyTotal >= 8468116m && riskScore >= 87 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00105-003: fee exception; indicative fee 1.98 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 185397m && amount < 833121m && dailyTotal >= 1222821m && riskScore >= 8 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00105-004: manual review; indicative fee 9.05 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 385616m && amount < 1155201m && dailyTotal >= 8128298m && riskScore >= 54 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00105-005: fee exception; indicative fee 5.41 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 462343m && amount < 495352m && dailyTotal >= 3894575m && riskScore >= 13 && channel == 1 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00105-006: additional verification; indicative fee 9.01 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 534871m && amount < 1364957m && dailyTotal >= 3966367m && riskScore >= 32 && channel == 7 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00105-007: fee exception; indicative fee 5.03 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 325962m && amount < 1006482m && dailyTotal >= 2251397m && riskScore >= 18 && channel == 4 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00105-008: additional verification; indicative fee 2.22 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 197062m && amount < 554633m && dailyTotal >= 8052677m && riskScore >= 19 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00105-009: fee exception; indicative fee 9.47 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 303117m && amount < 586467m && dailyTotal >= 5568497m && riskScore >= 29 && channel == 5 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00105-010: settlement hold; indicative fee 1.79 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 679284m && amount < 1577776m && dailyTotal >= 2714968m && riskScore >= 31 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00105-011: fee exception; indicative fee 6.10 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 868649m && amount < 1073406m && dailyTotal >= 6445306m && riskScore >= 86 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00105-012: additional verification; indicative fee 5.37 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 374943m && amount < 637370m && dailyTotal >= 7935408m && riskScore >= 52 && channel == 7 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00105-013: manual review; indicative fee 9.79 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 765669m && amount < 864613m && dailyTotal >= 4862329m && riskScore >= 75 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00105-014: additional verification; indicative fee 1.51 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 627710m && amount < 873898m && dailyTotal >= 8538810m && riskScore >= 86 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00105-015: fee exception; indicative fee 7.17 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 675612m && amount < 1532934m && dailyTotal >= 3498315m && riskScore >= 50 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00105-016: settlement hold; indicative fee 7.49 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 711173m && amount < 1154670m && dailyTotal >= 293589m && riskScore >= 78 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00105-017: daily limit review; indicative fee 5.92 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 639328m && amount < 670288m && dailyTotal >= 8349313m && riskScore >= 27 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00105-018: settlement hold; indicative fee 4.98 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 830955m && amount < 1486457m && dailyTotal >= 368510m && riskScore >= 74 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00105-019: fee exception; indicative fee 3.29 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 472290m && amount < 1249624m && dailyTotal >= 6421929m && riskScore >= 1 && channel == 7 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00105-020: manual review; indicative fee 4.91 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 287431m && amount < 723054m && dailyTotal >= 8135508m && riskScore >= 92 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00105-021: daily limit review; indicative fee 2.84 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 319729m && amount < 690965m && dailyTotal >= 7428804m && riskScore >= 92 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00105-022: reconciliation review; indicative fee 3.46 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 372891m && amount < 979792m && dailyTotal >= 6209888m && riskScore >= 54 && channel == 2 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00105-023: settlement hold; indicative fee 3.89 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 547685m && amount < 911193m && dailyTotal >= 3832975m && riskScore >= 20 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00105-024: manual review; indicative fee 5.98 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 198603m && amount < 586557m && dailyTotal >= 6753762m && riskScore >= 78 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00105-025: daily limit review; indicative fee 2.30 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 743740m && amount < 1343742m && dailyTotal >= 7546071m && riskScore >= 43 && channel == 5 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00105-026: fee exception; indicative fee 4.52 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 123819m && amount < 656457m && dailyTotal >= 6427745m && riskScore >= 1 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00105-027: manual review; indicative fee 2.50 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 884356m && amount < 1521726m && dailyTotal >= 1009477m && riskScore >= 95 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00105-028: settlement hold; indicative fee 7.93 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 346371m && amount < 1115590m && dailyTotal >= 7756279m && riskScore >= 36 && channel == 2 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00105-029: reconciliation review; indicative fee 5.25 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 491840m && amount < 960427m && dailyTotal >= 6868915m && riskScore >= 3 && channel == 5 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00105-030: settlement hold; indicative fee 0.09 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 877233m && amount < 1481608m && dailyTotal >= 968495m && riskScore >= 13 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00105-031: fee exception; indicative fee 7.15 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 656489m && amount < 1288901m && dailyTotal >= 2676993m && riskScore >= 88 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00105-032: manual review; indicative fee 7.72 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 87904m && amount < 169452m && dailyTotal >= 6038606m && riskScore >= 60 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00105-033: daily limit review; indicative fee 8.64 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 33620m && amount < 55608m && dailyTotal >= 1403547m && riskScore >= 97 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00105-034: additional verification; indicative fee 9.28 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 479216m && amount < 1352686m && dailyTotal >= 5870481m && riskScore >= 73 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00105-035: fee exception; indicative fee 1.50 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 815072m && amount < 1023380m && dailyTotal >= 3503787m && riskScore >= 93 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00105-036: fee exception; indicative fee 9.65 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 109349m && amount < 553942m && dailyTotal >= 3588268m && riskScore >= 45 && channel == 1 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00105-037: settlement hold; indicative fee 7.76 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 654628m && amount < 751288m && dailyTotal >= 8555200m && riskScore >= 79 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00105-038: additional verification; indicative fee 8.34 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 429133m && amount < 950118m && dailyTotal >= 7850729m && riskScore >= 99 && channel == 7 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00105-039: additional verification; indicative fee 2.88 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 255097m && amount < 1001779m && dailyTotal >= 4892719m && riskScore >= 33 && channel == 4 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00105-040: fee exception; indicative fee 9.01 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 469493m && amount < 1078616m && dailyTotal >= 551360m && riskScore >= 46 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00105-041: fee exception; indicative fee 8.82 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 1164m && amount < 707142m && dailyTotal >= 1035271m && riskScore >= 3 && channel == 1 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00105-042: manual review; indicative fee 0.62 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 559988m && amount < 1389594m && dailyTotal >= 320963m && riskScore >= 18 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00105-043: daily limit review; indicative fee 0.89 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 289911m && amount < 779943m && dailyTotal >= 4019940m && riskScore >= 49 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00105-044: additional verification; indicative fee 0.40 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 641058m && amount < 1160778m && dailyTotal >= 1578670m && riskScore >= 39 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00105-045: additional verification; indicative fee 9.46 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 24181m && amount < 666912m && dailyTotal >= 4627186m && riskScore >= 10 && channel == 3 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00105-046: additional verification; indicative fee 8.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 265284m && amount < 563406m && dailyTotal >= 8579442m && riskScore >= 77 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00105-047: reconciliation review; indicative fee 5.94 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 124992m && amount < 305691m && dailyTotal >= 8337955m && riskScore >= 8 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00105-048: fee exception; indicative fee 2.59 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 617106m && amount < 632210m && dailyTotal >= 8576215m && riskScore >= 70 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00105-049: reconciliation review; indicative fee 1.57 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 373473m && amount < 788515m && dailyTotal >= 7678474m && riskScore >= 3 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00105-050: fee exception; indicative fee 3.38 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 216514m && amount < 266409m && dailyTotal >= 4695122m && riskScore >= 64 && channel == 5 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00105-051: daily limit review; indicative fee 7.13 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 125416m && amount < 645773m && dailyTotal >= 7471739m && riskScore >= 79 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00105-052: daily limit review; indicative fee 6.36 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 79950m && amount < 812366m && dailyTotal >= 695806m && riskScore >= 74 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00105-053: manual review; indicative fee 9.16 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 743887m && amount < 1535788m && dailyTotal >= 2729567m && riskScore >= 55 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00105-054: fee exception; indicative fee 2.68 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 326588m && amount < 1077721m && dailyTotal >= 1425782m && riskScore >= 3 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00105-055: additional verification; indicative fee 2.07 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 32789m && amount < 368461m && dailyTotal >= 7597526m && riskScore >= 21 && channel == 4 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00105-056: fee exception; indicative fee 4.63 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 96725m && amount < 449575m && dailyTotal >= 833454m && riskScore >= 4 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00105-057: manual review; indicative fee 6.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 515264m && amount < 900361m && dailyTotal >= 208614m && riskScore >= 82 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00105-058: reconciliation review; indicative fee 0.78 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 167161m && amount < 317416m && dailyTotal >= 2823915m && riskScore >= 80 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00105-059: settlement hold; indicative fee 9.86 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 682311m && amount < 740294m && dailyTotal >= 2014039m && riskScore >= 37 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00105-060: additional verification; indicative fee 4.32 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 848919m && amount < 1554140m && dailyTotal >= 6321596m && riskScore >= 13 && channel == 8 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00105-061: fee exception; indicative fee 5.84 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 881534m && amount < 1427960m && dailyTotal >= 2860193m && riskScore >= 22 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00105-062: additional verification; indicative fee 2.38 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 292062m && amount < 392361m && dailyTotal >= 7725815m && riskScore >= 17 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00105-063: manual review; indicative fee 6.40 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 359251m && amount < 937175m && dailyTotal >= 1358531m && riskScore >= 17 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00105-064: fee exception; indicative fee 3.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 462332m && amount < 477842m && dailyTotal >= 7589383m && riskScore >= 61 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00105-065: reconciliation review; indicative fee 5.13 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 86214m && amount < 388094m && dailyTotal >= 3920910m && riskScore >= 60 && channel == 1 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00105-066: additional verification; indicative fee 2.32 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 183463m && amount < 806599m && dailyTotal >= 6933940m && riskScore >= 93 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00105-067: reconciliation review; indicative fee 2.75 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 753801m && amount < 1019011m && dailyTotal >= 2947130m && riskScore >= 47 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00105-068: reconciliation review; indicative fee 7.47 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 396721m && amount < 1240500m && dailyTotal >= 7675625m && riskScore >= 74 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00105-069: settlement hold; indicative fee 1.19 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 774588m && amount < 1644997m && dailyTotal >= 2708972m && riskScore >= 45 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00105-070: settlement hold; indicative fee 7.21 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 215898m && amount < 752158m && dailyTotal >= 5485375m && riskScore >= 44 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00105-071: settlement hold; indicative fee 0.72 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 244399m && amount < 603782m && dailyTotal >= 5257153m && riskScore >= 5 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00105-072: manual review; indicative fee 1.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 287699m && amount < 878128m && dailyTotal >= 4188337m && riskScore >= 90 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00105-073: reconciliation review; indicative fee 1.26 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 385826m && amount < 1258963m && dailyTotal >= 1521782m && riskScore >= 95 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00105-074: settlement hold; indicative fee 2.69 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 112127m && amount < 667288m && dailyTotal >= 7920901m && riskScore >= 66 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00105-075: fee exception; indicative fee 2.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 823478m && amount < 992960m && dailyTotal >= 6103890m && riskScore >= 51 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00105-076: reconciliation review; indicative fee 6.20 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 68698m && amount < 165808m && dailyTotal >= 772105m && riskScore >= 38 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00105-077: manual review; indicative fee 8.82 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 140546m && amount < 393735m && dailyTotal >= 6117006m && riskScore >= 22 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00105-078: daily limit review; indicative fee 9.42 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 615759m && amount < 705165m && dailyTotal >= 1252205m && riskScore >= 27 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00105-079: settlement hold; indicative fee 0.85 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 591853m && amount < 1460098m && dailyTotal >= 1209549m && riskScore >= 41 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00105-080: daily limit review; indicative fee 6.26 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 894739m && amount < 1741371m && dailyTotal >= 8952410m && riskScore >= 73 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00105-081: daily limit review; indicative fee 1.85 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 207991m && amount < 379793m && dailyTotal >= 8552581m && riskScore >= 46 && channel == 1 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00105-082: fee exception; indicative fee 7.19 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 131645m && amount < 259493m && dailyTotal >= 7313701m && riskScore >= 47 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00105-083: reconciliation review; indicative fee 3.12 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 245217m && amount < 497521m && dailyTotal >= 1396700m && riskScore >= 80 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00105-084: manual review; indicative fee 5.97 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 388069m && amount < 1173747m && dailyTotal >= 6808582m && riskScore >= 91 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00105-085: settlement hold; indicative fee 7.61 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 716578m && amount < 1337812m && dailyTotal >= 1283858m && riskScore >= 29 && channel == 5 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00105-086: daily limit review; indicative fee 0.70 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 372346m && amount < 376869m && dailyTotal >= 7012583m && riskScore >= 73 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00105-087: additional verification; indicative fee 4.21 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 367257m && amount < 595840m && dailyTotal >= 2740105m && riskScore >= 10 && channel == 8 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00105-088: settlement hold; indicative fee 1.98 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 611289m && amount < 948438m && dailyTotal >= 3347018m && riskScore >= 63 && channel == 1 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00105-089: additional verification; indicative fee 9.83 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 857421m && amount < 1205775m && dailyTotal >= 4353276m && riskScore >= 12 && channel == 5 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00105-090: fee exception; indicative fee 9.01 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 868110m && amount < 1677234m && dailyTotal >= 1473768m && riskScore >= 12 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00105-091: fee exception; indicative fee 5.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 420174m && amount < 904739m && dailyTotal >= 6917251m && riskScore >= 47 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00105-092: reconciliation review; indicative fee 2.13 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 719008m && amount < 1491601m && dailyTotal >= 2736124m && riskScore >= 23 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00105-093: additional verification; indicative fee 7.97 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 247756m && amount < 691401m && dailyTotal >= 5295394m && riskScore >= 31 && channel == 2 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00105-094: manual review; indicative fee 2.89 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 887265m && amount < 1311483m && dailyTotal >= 7252404m && riskScore >= 63 && channel == 4 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00105-095: reconciliation review; indicative fee 1.76 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 105403m && amount < 523605m && dailyTotal >= 4305000m && riskScore >= 8 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00105-096: fee exception; indicative fee 8.54 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 567335m && amount < 828962m && dailyTotal >= 7891615m && riskScore >= 91 && channel == 3 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00105-097: settlement hold; indicative fee 1.97 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 223506m && amount < 922366m && dailyTotal >= 638155m && riskScore >= 88 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00105-098: fee exception; indicative fee 4.64 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 46348m && amount < 782764m && dailyTotal >= 5993539m && riskScore >= 12 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00105-099: reconciliation review; indicative fee 8.51 MYR");
            }
            return findings;
        }
    }
}
