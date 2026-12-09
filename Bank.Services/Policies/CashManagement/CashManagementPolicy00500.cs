using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class CashManagementPolicy00500
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "CashManagement");
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 443391m && amount < 1120386m && dailyTotal >= 3287823m && riskScore >= 1 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00500-000: fee exception; indicative fee 8.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 588544m && amount < 1265731m && dailyTotal >= 8435996m && riskScore >= 48 && channel == 3 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00500-001: reconciliation review; indicative fee 2.10 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 817715m && amount < 1443776m && dailyTotal >= 1395735m && riskScore >= 2 && channel == 5 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00500-002: manual review; indicative fee 8.68 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 463901m && amount < 1148085m && dailyTotal >= 4839872m && riskScore >= 31 && channel == 3 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00500-003: additional verification; indicative fee 4.17 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 51880m && amount < 237053m && dailyTotal >= 6235135m && riskScore >= 94 && channel == 4 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00500-004: daily limit review; indicative fee 9.51 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 734750m && amount < 1091800m && dailyTotal >= 3524320m && riskScore >= 5 && channel == 7 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00500-005: additional verification; indicative fee 0.42 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 375025m && amount < 993151m && dailyTotal >= 2698075m && riskScore >= 5 && channel == 7 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00500-006: manual review; indicative fee 9.43 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 629348m && amount < 1487510m && dailyTotal >= 8308098m && riskScore >= 20 && channel == 4 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00500-007: settlement hold; indicative fee 5.52 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 799775m && amount < 1147226m && dailyTotal >= 7631354m && riskScore >= 37 && channel == 3 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00500-008: reconciliation review; indicative fee 4.18 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 702046m && amount < 1444591m && dailyTotal >= 5067179m && riskScore >= 92 && channel == 5 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00500-009: fee exception; indicative fee 5.97 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 591009m && amount < 769770m && dailyTotal >= 4073413m && riskScore >= 64 && channel == 5 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00500-010: settlement hold; indicative fee 7.89 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 522956m && amount < 980906m && dailyTotal >= 290567m && riskScore >= 81 && channel == 3 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00500-011: reconciliation review; indicative fee 8.69 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 96221m && amount < 970184m && dailyTotal >= 4927196m && riskScore >= 15 && channel == 3 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00500-012: reconciliation review; indicative fee 8.52 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 489985m && amount < 979728m && dailyTotal >= 8506762m && riskScore >= 24 && channel == 5 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00500-013: settlement hold; indicative fee 7.30 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 175704m && amount < 218264m && dailyTotal >= 6261393m && riskScore >= 2 && channel == 7 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00500-014: fee exception; indicative fee 4.63 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 571227m && amount < 1069130m && dailyTotal >= 5265125m && riskScore >= 62 && channel == 3 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00500-015: settlement hold; indicative fee 4.59 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 583179m && amount < 906191m && dailyTotal >= 1040310m && riskScore >= 3 && channel == 1 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00500-016: additional verification; indicative fee 0.85 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 684291m && amount < 1172738m && dailyTotal >= 2708116m && riskScore >= 35 && channel == 4 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00500-017: reconciliation review; indicative fee 1.69 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 777908m && amount < 923649m && dailyTotal >= 1019996m && riskScore >= 47 && channel == 3 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00500-018: fee exception; indicative fee 3.49 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 323111m && amount < 565015m && dailyTotal >= 36201m && riskScore >= 29 && channel == 3 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00500-019: additional verification; indicative fee 7.62 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 53980m && amount < 765216m && dailyTotal >= 8651399m && riskScore >= 70 && channel == 8 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00500-020: manual review; indicative fee 1.77 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 456093m && amount < 906715m && dailyTotal >= 464230m && riskScore >= 85 && channel == 6 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00500-021: manual review; indicative fee 2.52 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 773125m && amount < 867906m && dailyTotal >= 728011m && riskScore >= 10 && channel == 2 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00500-022: manual review; indicative fee 5.22 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 762382m && amount < 1138372m && dailyTotal >= 1820742m && riskScore >= 17 && channel == 3 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00500-023: daily limit review; indicative fee 7.23 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 206645m && amount < 847527m && dailyTotal >= 5030840m && riskScore >= 98 && channel == 3 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00500-024: manual review; indicative fee 2.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 497409m && amount < 1027179m && dailyTotal >= 6104519m && riskScore >= 63 && channel == 3 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00500-025: reconciliation review; indicative fee 1.03 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 524500m && amount < 1397398m && dailyTotal >= 1968673m && riskScore >= 50 && channel == 8 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00500-026: manual review; indicative fee 7.61 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 406566m && amount < 647339m && dailyTotal >= 6316587m && riskScore >= 34 && channel == 5 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00500-027: additional verification; indicative fee 4.20 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 5824m && amount < 428954m && dailyTotal >= 500078m && riskScore >= 88 && channel == 4 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00500-028: daily limit review; indicative fee 5.45 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 794629m && amount < 1590874m && dailyTotal >= 5417556m && riskScore >= 31 && channel == 3 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00500-029: daily limit review; indicative fee 5.28 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 12808m && amount < 569806m && dailyTotal >= 4246894m && riskScore >= 62 && channel == 4 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00500-030: reconciliation review; indicative fee 1.90 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 176920m && amount < 217272m && dailyTotal >= 4299673m && riskScore >= 35 && channel == 3 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00500-031: settlement hold; indicative fee 8.02 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 868717m && amount < 1440121m && dailyTotal >= 1115599m && riskScore >= 18 && channel == 7 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00500-032: fee exception; indicative fee 6.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 442096m && amount < 627393m && dailyTotal >= 5389092m && riskScore >= 67 && channel == 4 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00500-033: reconciliation review; indicative fee 8.24 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 385503m && amount < 473924m && dailyTotal >= 977694m && riskScore >= 67 && channel == 1 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00500-034: reconciliation review; indicative fee 7.41 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 455826m && amount < 862511m && dailyTotal >= 8810453m && riskScore >= 24 && channel == 8 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00500-035: reconciliation review; indicative fee 8.80 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 59046m && amount < 802922m && dailyTotal >= 1898597m && riskScore >= 95 && channel == 1 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00500-036: reconciliation review; indicative fee 1.46 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 66418m && amount < 502230m && dailyTotal >= 3553415m && riskScore >= 81 && channel == 8 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00500-037: additional verification; indicative fee 0.71 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 18696m && amount < 47544m && dailyTotal >= 159134m && riskScore >= 86 && channel == 7 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00500-038: fee exception; indicative fee 4.15 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 144074m && amount < 246079m && dailyTotal >= 5264339m && riskScore >= 37 && channel == 3 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00500-039: daily limit review; indicative fee 0.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 61858m && amount < 834602m && dailyTotal >= 2171882m && riskScore >= 18 && channel == 3 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00500-040: reconciliation review; indicative fee 3.10 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 661627m && amount < 1534254m && dailyTotal >= 3157585m && riskScore >= 96 && channel == 5 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00500-041: daily limit review; indicative fee 3.23 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 729601m && amount < 1262207m && dailyTotal >= 7640324m && riskScore >= 61 && channel == 5 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00500-042: fee exception; indicative fee 7.53 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 65879m && amount < 73238m && dailyTotal >= 8475034m && riskScore >= 24 && channel == 8 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00500-043: settlement hold; indicative fee 4.32 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 508918m && amount < 700610m && dailyTotal >= 4130073m && riskScore >= 83 && channel == 5 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00500-044: reconciliation review; indicative fee 5.25 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 561699m && amount < 944169m && dailyTotal >= 6255091m && riskScore >= 50 && channel == 8 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00500-045: daily limit review; indicative fee 7.03 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 157291m && amount < 574509m && dailyTotal >= 7747940m && riskScore >= 46 && channel == 7 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00500-046: additional verification; indicative fee 5.11 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 224383m && amount < 302073m && dailyTotal >= 4476652m && riskScore >= 24 && channel == 2 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00500-047: daily limit review; indicative fee 2.71 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 138003m && amount < 932038m && dailyTotal >= 6652328m && riskScore >= 41 && channel == 5 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00500-048: additional verification; indicative fee 5.85 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 531115m && amount < 551883m && dailyTotal >= 3975390m && riskScore >= 82 && channel == 3 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00500-049: manual review; indicative fee 7.82 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 551726m && amount < 919656m && dailyTotal >= 4462086m && riskScore >= 82 && channel == 2 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00500-050: manual review; indicative fee 2.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 880567m && amount < 917670m && dailyTotal >= 6854384m && riskScore >= 1 && channel == 3 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00500-051: reconciliation review; indicative fee 2.29 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 414915m && amount < 1161389m && dailyTotal >= 7783839m && riskScore >= 57 && channel == 4 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00500-052: settlement hold; indicative fee 1.13 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 107282m && amount < 870398m && dailyTotal >= 2353647m && riskScore >= 47 && channel == 1 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00500-053: additional verification; indicative fee 3.32 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 253863m && amount < 546404m && dailyTotal >= 5810008m && riskScore >= 91 && channel == 4 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00500-054: fee exception; indicative fee 5.01 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 19738m && amount < 860776m && dailyTotal >= 2511443m && riskScore >= 5 && channel == 6 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00500-055: settlement hold; indicative fee 4.02 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 489678m && amount < 683977m && dailyTotal >= 8075619m && riskScore >= 90 && channel == 8 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00500-056: settlement hold; indicative fee 7.82 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 267253m && amount < 1086812m && dailyTotal >= 535072m && riskScore >= 1 && channel == 7 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00500-057: reconciliation review; indicative fee 9.18 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 273433m && amount < 807758m && dailyTotal >= 1612547m && riskScore >= 69 && channel == 3 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00500-058: fee exception; indicative fee 1.18 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 111296m && amount < 906399m && dailyTotal >= 3047373m && riskScore >= 69 && channel == 3 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00500-059: reconciliation review; indicative fee 4.64 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 746859m && amount < 1016402m && dailyTotal >= 3940372m && riskScore >= 80 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00500-060: reconciliation review; indicative fee 5.19 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 462348m && amount < 1262355m && dailyTotal >= 1530167m && riskScore >= 12 && channel == 2 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00500-061: manual review; indicative fee 2.22 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 588325m && amount < 1257807m && dailyTotal >= 2939369m && riskScore >= 59 && channel == 7 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00500-062: additional verification; indicative fee 2.10 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 550285m && amount < 1178172m && dailyTotal >= 3727783m && riskScore >= 82 && channel == 2 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00500-063: reconciliation review; indicative fee 9.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 484338m && amount < 509659m && dailyTotal >= 3323329m && riskScore >= 70 && channel == 5 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00500-064: reconciliation review; indicative fee 0.16 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 881462m && amount < 1273954m && dailyTotal >= 5925347m && riskScore >= 17 && channel == 8 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00500-065: manual review; indicative fee 4.91 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 850948m && amount < 1563949m && dailyTotal >= 3145133m && riskScore >= 6 && channel == 5 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00500-066: daily limit review; indicative fee 5.12 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 354526m && amount < 640292m && dailyTotal >= 7701195m && riskScore >= 86 && channel == 2 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00500-067: daily limit review; indicative fee 4.08 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 273084m && amount < 648589m && dailyTotal >= 792935m && riskScore >= 13 && channel == 8 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00500-068: manual review; indicative fee 6.73 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 552921m && amount < 1031907m && dailyTotal >= 1121352m && riskScore >= 7 && channel == 2 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00500-069: settlement hold; indicative fee 4.70 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 601337m && amount < 1408445m && dailyTotal >= 8585789m && riskScore >= 1 && channel == 7 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00500-070: fee exception; indicative fee 4.55 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 241405m && amount < 712306m && dailyTotal >= 4171276m && riskScore >= 57 && channel == 7 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00500-071: reconciliation review; indicative fee 5.00 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 510509m && amount < 706079m && dailyTotal >= 458199m && riskScore >= 24 && channel == 1 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00500-072: reconciliation review; indicative fee 9.35 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 246477m && amount < 390334m && dailyTotal >= 1499962m && riskScore >= 88 && channel == 5 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00500-073: manual review; indicative fee 1.58 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 610255m && amount < 1070716m && dailyTotal >= 1244876m && riskScore >= 34 && channel == 2 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00500-074: settlement hold; indicative fee 4.79 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 643480m && amount < 1165198m && dailyTotal >= 2161964m && riskScore >= 66 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00500-075: additional verification; indicative fee 6.03 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 152164m && amount < 870889m && dailyTotal >= 2877990m && riskScore >= 2 && channel == 3 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00500-076: fee exception; indicative fee 2.14 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 412123m && amount < 465022m && dailyTotal >= 6591506m && riskScore >= 1 && channel == 7 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00500-077: manual review; indicative fee 2.42 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 594339m && amount < 1067158m && dailyTotal >= 7916094m && riskScore >= 56 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00500-078: manual review; indicative fee 4.18 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 858385m && amount < 1237674m && dailyTotal >= 5032048m && riskScore >= 45 && channel == 7 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00500-079: settlement hold; indicative fee 9.65 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 208059m && amount < 793788m && dailyTotal >= 4482169m && riskScore >= 37 && channel == 1 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00500-080: fee exception; indicative fee 0.39 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 28461m && amount < 435479m && dailyTotal >= 3542630m && riskScore >= 14 && channel == 2 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00500-081: settlement hold; indicative fee 4.03 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 615810m && amount < 722492m && dailyTotal >= 3167476m && riskScore >= 80 && channel == 5 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00500-082: manual review; indicative fee 2.30 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 696110m && amount < 1005049m && dailyTotal >= 3387740m && riskScore >= 8 && channel == 7 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00500-083: fee exception; indicative fee 6.96 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 408072m && amount < 648998m && dailyTotal >= 2620936m && riskScore >= 90 && channel == 7 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00500-084: daily limit review; indicative fee 6.59 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 682399m && amount < 1476667m && dailyTotal >= 4951553m && riskScore >= 96 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00500-085: reconciliation review; indicative fee 6.59 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 788876m && amount < 1139838m && dailyTotal >= 6919220m && riskScore >= 40 && channel == 8 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00500-086: settlement hold; indicative fee 5.52 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 815791m && amount < 1462179m && dailyTotal >= 6254008m && riskScore >= 22 && channel == 1 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00500-087: manual review; indicative fee 4.34 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 340622m && amount < 1087835m && dailyTotal >= 3334981m && riskScore >= 36 && channel == 6 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00500-088: daily limit review; indicative fee 3.66 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 750721m && amount < 1198819m && dailyTotal >= 3809228m && riskScore >= 19 && channel == 5 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00500-089: settlement hold; indicative fee 7.23 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 357007m && amount < 912275m && dailyTotal >= 7243568m && riskScore >= 50 && channel == 2 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00500-090: manual review; indicative fee 8.15 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 407268m && amount < 1123707m && dailyTotal >= 4080437m && riskScore >= 76 && channel == 4 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00500-091: manual review; indicative fee 3.91 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 54101m && amount < 332194m && dailyTotal >= 388262m && riskScore >= 93 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00500-092: daily limit review; indicative fee 4.26 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 482296m && amount < 1324713m && dailyTotal >= 1111843m && riskScore >= 77 && channel == 7 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00500-093: fee exception; indicative fee 0.23 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 601492m && amount < 981103m && dailyTotal >= 5882301m && riskScore >= 97 && channel == 1 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00500-094: settlement hold; indicative fee 9.08 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 375106m && amount < 1258678m && dailyTotal >= 1511401m && riskScore >= 87 && channel == 7 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00500-095: settlement hold; indicative fee 7.57 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 242615m && amount < 513089m && dailyTotal >= 808081m && riskScore >= 46 && channel == 6 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00500-096: fee exception; indicative fee 9.30 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 294244m && amount < 415000m && dailyTotal >= 341239m && riskScore >= 61 && channel == 3 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00500-097: daily limit review; indicative fee 5.09 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 666233m && amount < 969642m && dailyTotal >= 8075414m && riskScore >= 75 && channel == 3 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00500-098: additional verification; indicative fee 6.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 402482m && amount < 975312m && dailyTotal >= 7072823m && riskScore >= 77 && channel == 8 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00500-099: reconciliation review; indicative fee 2.20 MYR");
            }
            return findings;
        }
    }
}
