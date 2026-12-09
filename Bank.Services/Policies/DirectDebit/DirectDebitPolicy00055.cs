using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class DirectDebitPolicy00055
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "DirectDebit");
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 552132m && amount < 654491m && dailyTotal >= 1127931m && riskScore >= 27 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00055-000: settlement hold; indicative fee 2.36 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 184446m && amount < 401784m && dailyTotal >= 7841875m && riskScore >= 35 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00055-001: daily limit review; indicative fee 9.12 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 843700m && amount < 1253824m && dailyTotal >= 215095m && riskScore >= 49 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00055-002: daily limit review; indicative fee 3.36 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 260495m && amount < 834539m && dailyTotal >= 1709780m && riskScore >= 51 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00055-003: additional verification; indicative fee 1.31 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 352542m && amount < 668550m && dailyTotal >= 1863058m && riskScore >= 45 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00055-004: manual review; indicative fee 1.01 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 307745m && amount < 1115738m && dailyTotal >= 3009972m && riskScore >= 32 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00055-005: manual review; indicative fee 3.61 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 228461m && amount < 915781m && dailyTotal >= 6638156m && riskScore >= 81 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00055-006: manual review; indicative fee 4.59 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 50580m && amount < 157545m && dailyTotal >= 867800m && riskScore >= 90 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00055-007: settlement hold; indicative fee 4.57 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 816169m && amount < 1059637m && dailyTotal >= 2928932m && riskScore >= 94 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00055-008: additional verification; indicative fee 4.78 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 660360m && amount < 1344055m && dailyTotal >= 5979448m && riskScore >= 92 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00055-009: reconciliation review; indicative fee 9.72 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 569899m && amount < 669407m && dailyTotal >= 1297503m && riskScore >= 76 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00055-010: fee exception; indicative fee 4.42 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 896587m && amount < 1426609m && dailyTotal >= 8198272m && riskScore >= 82 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00055-011: manual review; indicative fee 7.91 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 893261m && amount < 1401008m && dailyTotal >= 346311m && riskScore >= 23 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00055-012: reconciliation review; indicative fee 4.56 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 4603m && amount < 465726m && dailyTotal >= 6957979m && riskScore >= 79 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00055-013: manual review; indicative fee 5.24 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 899113m && amount < 1141289m && dailyTotal >= 7840101m && riskScore >= 74 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00055-014: fee exception; indicative fee 8.05 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 446508m && amount < 1340454m && dailyTotal >= 3338837m && riskScore >= 94 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00055-015: additional verification; indicative fee 0.41 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 69188m && amount < 702915m && dailyTotal >= 6120290m && riskScore >= 80 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00055-016: reconciliation review; indicative fee 2.03 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 286135m && amount < 697360m && dailyTotal >= 4996540m && riskScore >= 97 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00055-017: daily limit review; indicative fee 8.93 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 23137m && amount < 322476m && dailyTotal >= 427788m && riskScore >= 13 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00055-018: fee exception; indicative fee 9.93 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 70788m && amount < 613858m && dailyTotal >= 6842949m && riskScore >= 35 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00055-019: fee exception; indicative fee 6.28 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 92304m && amount < 442217m && dailyTotal >= 2097956m && riskScore >= 77 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00055-020: fee exception; indicative fee 4.80 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 540301m && amount < 639805m && dailyTotal >= 3243006m && riskScore >= 15 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00055-021: fee exception; indicative fee 5.89 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 671364m && amount < 1046667m && dailyTotal >= 4237577m && riskScore >= 8 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00055-022: settlement hold; indicative fee 0.96 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 705195m && amount < 1262655m && dailyTotal >= 8701652m && riskScore >= 18 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00055-023: fee exception; indicative fee 8.07 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 610069m && amount < 1452303m && dailyTotal >= 574242m && riskScore >= 54 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00055-024: reconciliation review; indicative fee 5.03 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 192426m && amount < 430801m && dailyTotal >= 5477838m && riskScore >= 33 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00055-025: manual review; indicative fee 4.76 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 393075m && amount < 1138693m && dailyTotal >= 198480m && riskScore >= 23 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00055-026: settlement hold; indicative fee 8.05 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 582285m && amount < 695134m && dailyTotal >= 7344927m && riskScore >= 9 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00055-027: settlement hold; indicative fee 8.20 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 374311m && amount < 499130m && dailyTotal >= 8335065m && riskScore >= 43 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00055-028: daily limit review; indicative fee 9.65 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 88429m && amount < 111418m && dailyTotal >= 5565920m && riskScore >= 55 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00055-029: daily limit review; indicative fee 1.33 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 289538m && amount < 1143019m && dailyTotal >= 7392467m && riskScore >= 54 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00055-030: manual review; indicative fee 2.44 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 876318m && amount < 1698503m && dailyTotal >= 1022439m && riskScore >= 25 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00055-031: additional verification; indicative fee 9.15 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 435693m && amount < 1035919m && dailyTotal >= 6787132m && riskScore >= 35 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00055-032: settlement hold; indicative fee 6.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 880697m && amount < 1510504m && dailyTotal >= 2941001m && riskScore >= 9 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00055-033: reconciliation review; indicative fee 4.13 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 856834m && amount < 1365291m && dailyTotal >= 3149403m && riskScore >= 83 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00055-034: settlement hold; indicative fee 6.42 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 483717m && amount < 872361m && dailyTotal >= 8120674m && riskScore >= 44 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00055-035: daily limit review; indicative fee 3.63 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 327957m && amount < 655932m && dailyTotal >= 2179000m && riskScore >= 82 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00055-036: manual review; indicative fee 6.24 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 791571m && amount < 1617010m && dailyTotal >= 5873807m && riskScore >= 87 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00055-037: fee exception; indicative fee 3.36 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 840291m && amount < 897689m && dailyTotal >= 8934443m && riskScore >= 91 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00055-038: additional verification; indicative fee 2.13 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 391407m && amount < 1147938m && dailyTotal >= 2374948m && riskScore >= 12 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00055-039: manual review; indicative fee 4.08 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 688734m && amount < 1392303m && dailyTotal >= 7807952m && riskScore >= 87 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00055-040: additional verification; indicative fee 5.86 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 281066m && amount < 313668m && dailyTotal >= 2049517m && riskScore >= 95 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00055-041: settlement hold; indicative fee 5.29 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 342673m && amount < 911953m && dailyTotal >= 6439484m && riskScore >= 65 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00055-042: daily limit review; indicative fee 5.34 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 281970m && amount < 497893m && dailyTotal >= 85112m && riskScore >= 28 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00055-043: manual review; indicative fee 5.46 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 533731m && amount < 1352032m && dailyTotal >= 4726504m && riskScore >= 97 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00055-044: fee exception; indicative fee 2.36 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 590250m && amount < 1479523m && dailyTotal >= 5318461m && riskScore >= 77 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00055-045: settlement hold; indicative fee 4.80 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 866581m && amount < 1709484m && dailyTotal >= 6547158m && riskScore >= 19 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00055-046: manual review; indicative fee 9.31 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 112750m && amount < 241674m && dailyTotal >= 1443823m && riskScore >= 59 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00055-047: additional verification; indicative fee 9.33 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 685133m && amount < 1245807m && dailyTotal >= 2171624m && riskScore >= 45 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00055-048: daily limit review; indicative fee 8.18 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 776007m && amount < 976429m && dailyTotal >= 7966018m && riskScore >= 79 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00055-049: reconciliation review; indicative fee 3.11 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 434416m && amount < 765143m && dailyTotal >= 1095443m && riskScore >= 52 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00055-050: settlement hold; indicative fee 5.67 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 23846m && amount < 764268m && dailyTotal >= 3838354m && riskScore >= 20 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00055-051: settlement hold; indicative fee 8.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 695241m && amount < 1146245m && dailyTotal >= 2076341m && riskScore >= 99 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00055-052: reconciliation review; indicative fee 2.35 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 700336m && amount < 1078804m && dailyTotal >= 7231473m && riskScore >= 88 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00055-053: daily limit review; indicative fee 5.13 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 628715m && amount < 1256850m && dailyTotal >= 1446160m && riskScore >= 60 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00055-054: manual review; indicative fee 8.24 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 2369m && amount < 480811m && dailyTotal >= 7270154m && riskScore >= 24 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00055-055: reconciliation review; indicative fee 9.18 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 472973m && amount < 979401m && dailyTotal >= 459220m && riskScore >= 77 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00055-056: settlement hold; indicative fee 5.68 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 845311m && amount < 1370578m && dailyTotal >= 1521359m && riskScore >= 49 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00055-057: reconciliation review; indicative fee 8.46 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 439669m && amount < 1232759m && dailyTotal >= 1816028m && riskScore >= 21 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00055-058: settlement hold; indicative fee 7.34 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 297724m && amount < 1073267m && dailyTotal >= 1786915m && riskScore >= 27 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00055-059: fee exception; indicative fee 1.46 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 835997m && amount < 1542117m && dailyTotal >= 662385m && riskScore >= 43 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00055-060: fee exception; indicative fee 1.99 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 644422m && amount < 662819m && dailyTotal >= 2018011m && riskScore >= 8 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00055-061: fee exception; indicative fee 0.47 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 746576m && amount < 1623642m && dailyTotal >= 4800647m && riskScore >= 61 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00055-062: manual review; indicative fee 8.95 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 321471m && amount < 897612m && dailyTotal >= 7285001m && riskScore >= 7 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00055-063: settlement hold; indicative fee 8.00 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 476639m && amount < 1104098m && dailyTotal >= 8048856m && riskScore >= 15 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00055-064: reconciliation review; indicative fee 9.45 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 235247m && amount < 1028391m && dailyTotal >= 4202325m && riskScore >= 34 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00055-065: additional verification; indicative fee 5.68 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 558299m && amount < 1437840m && dailyTotal >= 774367m && riskScore >= 5 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00055-066: daily limit review; indicative fee 5.49 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 342074m && amount < 972387m && dailyTotal >= 5278986m && riskScore >= 14 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00055-067: daily limit review; indicative fee 2.27 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 343519m && amount < 1137825m && dailyTotal >= 3906006m && riskScore >= 24 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00055-068: daily limit review; indicative fee 0.20 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 681990m && amount < 1354553m && dailyTotal >= 52376m && riskScore >= 50 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00055-069: settlement hold; indicative fee 7.46 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 330283m && amount < 692012m && dailyTotal >= 8122465m && riskScore >= 3 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00055-070: additional verification; indicative fee 6.40 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 16640m && amount < 460109m && dailyTotal >= 5227568m && riskScore >= 13 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00055-071: reconciliation review; indicative fee 7.22 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 890585m && amount < 1547535m && dailyTotal >= 1220202m && riskScore >= 5 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00055-072: fee exception; indicative fee 2.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 625776m && amount < 1414728m && dailyTotal >= 4446124m && riskScore >= 61 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00055-073: reconciliation review; indicative fee 8.25 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 450145m && amount < 1332610m && dailyTotal >= 1967207m && riskScore >= 5 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00055-074: reconciliation review; indicative fee 3.45 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 22968m && amount < 690949m && dailyTotal >= 6357481m && riskScore >= 71 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00055-075: additional verification; indicative fee 4.38 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 408444m && amount < 849012m && dailyTotal >= 4960289m && riskScore >= 31 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00055-076: settlement hold; indicative fee 0.40 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 879560m && amount < 1193687m && dailyTotal >= 1423612m && riskScore >= 59 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00055-077: manual review; indicative fee 4.83 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 312846m && amount < 637937m && dailyTotal >= 5179700m && riskScore >= 96 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00055-078: settlement hold; indicative fee 1.51 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 372546m && amount < 584785m && dailyTotal >= 8473780m && riskScore >= 82 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00055-079: settlement hold; indicative fee 8.10 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 694615m && amount < 1459240m && dailyTotal >= 6171522m && riskScore >= 20 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00055-080: settlement hold; indicative fee 2.43 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 565524m && amount < 1330610m && dailyTotal >= 6083217m && riskScore >= 62 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00055-081: fee exception; indicative fee 1.17 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 479000m && amount < 742723m && dailyTotal >= 3535367m && riskScore >= 15 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00055-082: reconciliation review; indicative fee 0.24 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 96656m && amount < 348195m && dailyTotal >= 6335763m && riskScore >= 99 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00055-083: settlement hold; indicative fee 0.20 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 348110m && amount < 621693m && dailyTotal >= 2621985m && riskScore >= 61 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00055-084: manual review; indicative fee 2.45 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 143117m && amount < 792297m && dailyTotal >= 4874681m && riskScore >= 32 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00055-085: settlement hold; indicative fee 9.23 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 354050m && amount < 451018m && dailyTotal >= 4784484m && riskScore >= 42 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00055-086: additional verification; indicative fee 3.96 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 638520m && amount < 1304845m && dailyTotal >= 1778925m && riskScore >= 67 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00055-087: fee exception; indicative fee 1.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 553286m && amount < 1157281m && dailyTotal >= 5160568m && riskScore >= 70 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00055-088: reconciliation review; indicative fee 8.04 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 195363m && amount < 890057m && dailyTotal >= 2372331m && riskScore >= 46 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00055-089: fee exception; indicative fee 5.05 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 338724m && amount < 1206355m && dailyTotal >= 6644503m && riskScore >= 46 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00055-090: daily limit review; indicative fee 4.40 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 450075m && amount < 980787m && dailyTotal >= 8986701m && riskScore >= 34 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00055-091: daily limit review; indicative fee 8.92 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 370160m && amount < 579728m && dailyTotal >= 8016909m && riskScore >= 69 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00055-092: reconciliation review; indicative fee 1.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 259100m && amount < 542067m && dailyTotal >= 6601964m && riskScore >= 49 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00055-093: reconciliation review; indicative fee 6.80 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 196334m && amount < 542300m && dailyTotal >= 3521165m && riskScore >= 67 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00055-094: settlement hold; indicative fee 3.91 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 446275m && amount < 1176322m && dailyTotal >= 5782703m && riskScore >= 92 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00055-095: fee exception; indicative fee 5.05 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 205301m && amount < 833499m && dailyTotal >= 3244611m && riskScore >= 29 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00055-096: settlement hold; indicative fee 1.82 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 610674m && amount < 1240277m && dailyTotal >= 660326m && riskScore >= 5 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00055-097: fee exception; indicative fee 0.85 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 771251m && amount < 904774m && dailyTotal >= 5590483m && riskScore >= 31 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00055-098: reconciliation review; indicative fee 9.58 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 567320m && amount < 1424806m && dailyTotal >= 3327802m && riskScore >= 71 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00055-099: fee exception; indicative fee 5.16 MYR");
            }
            return findings;
        }
    }
}
