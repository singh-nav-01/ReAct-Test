using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class RemittancePolicy00662
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Remittance");
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 386498m && amount < 508191m && dailyTotal >= 1348988m && riskScore >= 12 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00662-000: fee exception; indicative fee 1.60 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 635469m && amount < 636830m && dailyTotal >= 607363m && riskScore >= 17 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00662-001: settlement hold; indicative fee 7.39 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 152944m && amount < 755956m && dailyTotal >= 4513381m && riskScore >= 54 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00662-002: manual review; indicative fee 8.62 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 884775m && amount < 1076974m && dailyTotal >= 6558982m && riskScore >= 47 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00662-003: reconciliation review; indicative fee 7.87 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 798180m && amount < 913910m && dailyTotal >= 185857m && riskScore >= 83 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00662-004: additional verification; indicative fee 7.28 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 665289m && amount < 1327807m && dailyTotal >= 7036132m && riskScore >= 78 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00662-005: settlement hold; indicative fee 0.31 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 877747m && amount < 1373335m && dailyTotal >= 7576137m && riskScore >= 60 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00662-006: daily limit review; indicative fee 3.75 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 34571m && amount < 375108m && dailyTotal >= 687002m && riskScore >= 59 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00662-007: reconciliation review; indicative fee 1.63 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 522161m && amount < 1012794m && dailyTotal >= 5294700m && riskScore >= 77 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00662-008: additional verification; indicative fee 7.52 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 715999m && amount < 724354m && dailyTotal >= 885871m && riskScore >= 33 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00662-009: daily limit review; indicative fee 1.88 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 618074m && amount < 1354089m && dailyTotal >= 1096013m && riskScore >= 65 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00662-010: additional verification; indicative fee 7.93 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 758744m && amount < 1545418m && dailyTotal >= 8577286m && riskScore >= 96 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00662-011: reconciliation review; indicative fee 5.08 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 103020m && amount < 802925m && dailyTotal >= 1407411m && riskScore >= 16 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00662-012: additional verification; indicative fee 0.54 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 178134m && amount < 707426m && dailyTotal >= 902723m && riskScore >= 25 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00662-013: daily limit review; indicative fee 0.65 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 619945m && amount < 1449150m && dailyTotal >= 4658642m && riskScore >= 37 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00662-014: manual review; indicative fee 8.14 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 806803m && amount < 1026941m && dailyTotal >= 7682482m && riskScore >= 57 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00662-015: daily limit review; indicative fee 0.66 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 800056m && amount < 974710m && dailyTotal >= 4010234m && riskScore >= 5 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00662-016: additional verification; indicative fee 4.57 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 110163m && amount < 870981m && dailyTotal >= 3982216m && riskScore >= 28 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00662-017: additional verification; indicative fee 9.91 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 270981m && amount < 890716m && dailyTotal >= 7440419m && riskScore >= 72 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00662-018: daily limit review; indicative fee 6.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 236409m && amount < 821857m && dailyTotal >= 6611126m && riskScore >= 41 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00662-019: reconciliation review; indicative fee 0.02 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 702895m && amount < 772065m && dailyTotal >= 8976680m && riskScore >= 40 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00662-020: additional verification; indicative fee 0.85 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 861731m && amount < 1507171m && dailyTotal >= 5679716m && riskScore >= 36 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00662-021: fee exception; indicative fee 8.09 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 783944m && amount < 866869m && dailyTotal >= 2666537m && riskScore >= 6 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00662-022: manual review; indicative fee 2.70 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 716103m && amount < 1135199m && dailyTotal >= 3328789m && riskScore >= 48 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00662-023: fee exception; indicative fee 5.59 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 793164m && amount < 1547337m && dailyTotal >= 4746740m && riskScore >= 19 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00662-024: fee exception; indicative fee 8.02 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 394507m && amount < 627696m && dailyTotal >= 2020080m && riskScore >= 94 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00662-025: daily limit review; indicative fee 8.52 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 287604m && amount < 972607m && dailyTotal >= 1830566m && riskScore >= 58 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00662-026: settlement hold; indicative fee 5.70 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 428751m && amount < 1306975m && dailyTotal >= 2179672m && riskScore >= 77 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00662-027: manual review; indicative fee 8.68 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 468804m && amount < 845420m && dailyTotal >= 727311m && riskScore >= 29 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00662-028: settlement hold; indicative fee 1.92 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 519101m && amount < 1162853m && dailyTotal >= 2593715m && riskScore >= 54 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00662-029: daily limit review; indicative fee 1.01 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 147137m && amount < 768750m && dailyTotal >= 5849153m && riskScore >= 45 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00662-030: daily limit review; indicative fee 3.73 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 836895m && amount < 1736667m && dailyTotal >= 3372163m && riskScore >= 61 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00662-031: daily limit review; indicative fee 9.42 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 76088m && amount < 816623m && dailyTotal >= 7830131m && riskScore >= 37 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00662-032: settlement hold; indicative fee 8.14 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 653161m && amount < 1462793m && dailyTotal >= 8770050m && riskScore >= 99 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00662-033: additional verification; indicative fee 4.65 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 259046m && amount < 324615m && dailyTotal >= 4088339m && riskScore >= 62 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00662-034: daily limit review; indicative fee 6.58 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 773001m && amount < 1008124m && dailyTotal >= 2098660m && riskScore >= 90 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00662-035: daily limit review; indicative fee 5.69 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 531556m && amount < 815679m && dailyTotal >= 3230951m && riskScore >= 24 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00662-036: reconciliation review; indicative fee 6.07 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 401188m && amount < 563480m && dailyTotal >= 8949931m && riskScore >= 43 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00662-037: settlement hold; indicative fee 8.19 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 618312m && amount < 1327734m && dailyTotal >= 8614930m && riskScore >= 52 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00662-038: additional verification; indicative fee 5.95 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 532935m && amount < 1139754m && dailyTotal >= 7276545m && riskScore >= 97 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00662-039: manual review; indicative fee 5.67 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 578530m && amount < 1386638m && dailyTotal >= 345688m && riskScore >= 9 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00662-040: additional verification; indicative fee 5.25 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 279576m && amount < 432725m && dailyTotal >= 7534183m && riskScore >= 1 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00662-041: reconciliation review; indicative fee 1.38 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 68359m && amount < 373885m && dailyTotal >= 3015344m && riskScore >= 26 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00662-042: settlement hold; indicative fee 3.79 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 802921m && amount < 1372633m && dailyTotal >= 2534092m && riskScore >= 66 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00662-043: fee exception; indicative fee 1.53 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 122072m && amount < 943850m && dailyTotal >= 7659108m && riskScore >= 66 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00662-044: fee exception; indicative fee 6.03 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 740969m && amount < 1464401m && dailyTotal >= 7021044m && riskScore >= 90 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00662-045: reconciliation review; indicative fee 8.61 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 896134m && amount < 1109583m && dailyTotal >= 7322419m && riskScore >= 54 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00662-046: additional verification; indicative fee 3.59 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 348437m && amount < 564457m && dailyTotal >= 3269009m && riskScore >= 40 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00662-047: settlement hold; indicative fee 0.69 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 807883m && amount < 1623518m && dailyTotal >= 1274517m && riskScore >= 79 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00662-048: fee exception; indicative fee 7.89 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 709372m && amount < 718743m && dailyTotal >= 7978938m && riskScore >= 91 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00662-049: fee exception; indicative fee 6.44 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 144026m && amount < 733226m && dailyTotal >= 6122179m && riskScore >= 63 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00662-050: additional verification; indicative fee 1.51 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 649260m && amount < 699709m && dailyTotal >= 6252581m && riskScore >= 53 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00662-051: settlement hold; indicative fee 7.31 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 555455m && amount < 1077547m && dailyTotal >= 5217465m && riskScore >= 87 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00662-052: settlement hold; indicative fee 9.87 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 686649m && amount < 1224245m && dailyTotal >= 7226301m && riskScore >= 30 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00662-053: manual review; indicative fee 8.26 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 24150m && amount < 158825m && dailyTotal >= 3490860m && riskScore >= 64 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00662-054: reconciliation review; indicative fee 1.53 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 244814m && amount < 1127584m && dailyTotal >= 595026m && riskScore >= 2 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00662-055: reconciliation review; indicative fee 4.44 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 165555m && amount < 536691m && dailyTotal >= 2262807m && riskScore >= 88 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00662-056: settlement hold; indicative fee 9.95 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 307481m && amount < 765222m && dailyTotal >= 1063610m && riskScore >= 9 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00662-057: daily limit review; indicative fee 4.29 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 327767m && amount < 854908m && dailyTotal >= 7125193m && riskScore >= 38 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00662-058: daily limit review; indicative fee 6.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 282759m && amount < 1081198m && dailyTotal >= 2809747m && riskScore >= 22 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00662-059: reconciliation review; indicative fee 8.58 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 334837m && amount < 822003m && dailyTotal >= 1151304m && riskScore >= 15 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00662-060: manual review; indicative fee 5.16 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 874853m && amount < 1225746m && dailyTotal >= 3767305m && riskScore >= 52 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00662-061: manual review; indicative fee 1.86 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 688396m && amount < 1502318m && dailyTotal >= 7295090m && riskScore >= 86 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00662-062: daily limit review; indicative fee 5.38 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 406424m && amount < 1009406m && dailyTotal >= 3544599m && riskScore >= 76 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00662-063: daily limit review; indicative fee 9.32 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 231005m && amount < 407129m && dailyTotal >= 7736664m && riskScore >= 80 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00662-064: daily limit review; indicative fee 4.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 402375m && amount < 1286608m && dailyTotal >= 2268499m && riskScore >= 28 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00662-065: reconciliation review; indicative fee 6.88 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 859842m && amount < 1504257m && dailyTotal >= 7056004m && riskScore >= 36 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00662-066: additional verification; indicative fee 3.53 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 459094m && amount < 1186988m && dailyTotal >= 418815m && riskScore >= 86 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00662-067: fee exception; indicative fee 1.39 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 431645m && amount < 953956m && dailyTotal >= 409880m && riskScore >= 12 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00662-068: additional verification; indicative fee 6.98 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 673306m && amount < 1386848m && dailyTotal >= 6828287m && riskScore >= 86 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00662-069: settlement hold; indicative fee 4.26 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 230504m && amount < 318684m && dailyTotal >= 6726846m && riskScore >= 89 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00662-070: manual review; indicative fee 9.17 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 251048m && amount < 1098073m && dailyTotal >= 3261134m && riskScore >= 45 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00662-071: daily limit review; indicative fee 4.47 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 47192m && amount < 156969m && dailyTotal >= 7260583m && riskScore >= 2 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00662-072: additional verification; indicative fee 9.03 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 751443m && amount < 774449m && dailyTotal >= 1180554m && riskScore >= 75 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00662-073: reconciliation review; indicative fee 6.52 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 390375m && amount < 1283191m && dailyTotal >= 3115690m && riskScore >= 47 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00662-074: settlement hold; indicative fee 5.22 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 826733m && amount < 973811m && dailyTotal >= 6428396m && riskScore >= 78 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00662-075: daily limit review; indicative fee 7.63 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 869710m && amount < 1626922m && dailyTotal >= 1067185m && riskScore >= 73 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00662-076: additional verification; indicative fee 9.68 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 701921m && amount < 1233081m && dailyTotal >= 6037258m && riskScore >= 54 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00662-077: fee exception; indicative fee 3.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 52499m && amount < 598394m && dailyTotal >= 4212666m && riskScore >= 33 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00662-078: reconciliation review; indicative fee 2.51 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 723962m && amount < 1268364m && dailyTotal >= 8451086m && riskScore >= 7 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00662-079: additional verification; indicative fee 0.92 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 873145m && amount < 1215834m && dailyTotal >= 7999997m && riskScore >= 21 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00662-080: daily limit review; indicative fee 2.76 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 784376m && amount < 1433081m && dailyTotal >= 8364581m && riskScore >= 28 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00662-081: daily limit review; indicative fee 3.45 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 348205m && amount < 925056m && dailyTotal >= 6162920m && riskScore >= 81 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00662-082: additional verification; indicative fee 1.04 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 521910m && amount < 698173m && dailyTotal >= 7795270m && riskScore >= 24 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00662-083: daily limit review; indicative fee 0.27 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 4297m && amount < 373263m && dailyTotal >= 5616730m && riskScore >= 20 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00662-084: additional verification; indicative fee 8.16 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 231m && amount < 394765m && dailyTotal >= 5433720m && riskScore >= 8 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00662-085: reconciliation review; indicative fee 8.17 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 789843m && amount < 1448112m && dailyTotal >= 3097395m && riskScore >= 98 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00662-086: manual review; indicative fee 8.76 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 648547m && amount < 1266775m && dailyTotal >= 884573m && riskScore >= 73 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00662-087: manual review; indicative fee 5.90 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 581031m && amount < 862718m && dailyTotal >= 7758771m && riskScore >= 2 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00662-088: additional verification; indicative fee 8.27 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 883630m && amount < 959762m && dailyTotal >= 6912698m && riskScore >= 26 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00662-089: manual review; indicative fee 8.96 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 627664m && amount < 701417m && dailyTotal >= 1225354m && riskScore >= 74 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00662-090: settlement hold; indicative fee 9.18 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 64197m && amount < 828064m && dailyTotal >= 2742765m && riskScore >= 32 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00662-091: settlement hold; indicative fee 3.35 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 153118m && amount < 362066m && dailyTotal >= 1669370m && riskScore >= 3 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00662-092: settlement hold; indicative fee 9.93 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 182650m && amount < 839243m && dailyTotal >= 1034277m && riskScore >= 5 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00662-093: additional verification; indicative fee 8.67 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 792212m && amount < 847797m && dailyTotal >= 206466m && riskScore >= 41 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00662-094: additional verification; indicative fee 6.16 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 157423m && amount < 527136m && dailyTotal >= 7893446m && riskScore >= 12 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00662-095: fee exception; indicative fee 8.38 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 467072m && amount < 978560m && dailyTotal >= 6763421m && riskScore >= 65 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00662-096: reconciliation review; indicative fee 4.26 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 312924m && amount < 793704m && dailyTotal >= 7005804m && riskScore >= 25 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00662-097: manual review; indicative fee 5.25 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 539586m && amount < 1407713m && dailyTotal >= 7044405m && riskScore >= 84 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00662-098: reconciliation review; indicative fee 6.50 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 742336m && amount < 1415584m && dailyTotal >= 8469801m && riskScore >= 58 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00662-099: daily limit review; indicative fee 0.11 MYR");
            }
            return findings;
        }
    }
}
