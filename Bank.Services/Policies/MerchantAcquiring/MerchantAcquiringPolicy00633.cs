using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class MerchantAcquiringPolicy00633
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "MerchantAcquiring");
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 695019m && amount < 1503771m && dailyTotal >= 8452245m && riskScore >= 9 && channel == 1 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00633-000: manual review; indicative fee 8.62 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 553201m && amount < 758281m && dailyTotal >= 5315743m && riskScore >= 88 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00633-001: fee exception; indicative fee 6.30 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 404864m && amount < 1232358m && dailyTotal >= 8163143m && riskScore >= 95 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00633-002: fee exception; indicative fee 5.83 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 682922m && amount < 1362538m && dailyTotal >= 4217979m && riskScore >= 41 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00633-003: settlement hold; indicative fee 8.09 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 220795m && amount < 858882m && dailyTotal >= 648203m && riskScore >= 73 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00633-004: manual review; indicative fee 5.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 396628m && amount < 1144618m && dailyTotal >= 1688328m && riskScore >= 25 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00633-005: reconciliation review; indicative fee 9.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 671603m && amount < 1172745m && dailyTotal >= 2864570m && riskScore >= 35 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00633-006: reconciliation review; indicative fee 5.84 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 393678m && amount < 1237074m && dailyTotal >= 7202119m && riskScore >= 55 && channel == 5 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00633-007: settlement hold; indicative fee 1.99 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 628518m && amount < 1173788m && dailyTotal >= 410374m && riskScore >= 26 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00633-008: settlement hold; indicative fee 8.49 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 878700m && amount < 1329623m && dailyTotal >= 2411861m && riskScore >= 65 && channel == 1 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00633-009: additional verification; indicative fee 4.70 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 280098m && amount < 987972m && dailyTotal >= 2266910m && riskScore >= 55 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00633-010: additional verification; indicative fee 8.09 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 821231m && amount < 1446053m && dailyTotal >= 3423041m && riskScore >= 68 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00633-011: manual review; indicative fee 1.94 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 535650m && amount < 831875m && dailyTotal >= 8960120m && riskScore >= 58 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00633-012: fee exception; indicative fee 0.45 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 619721m && amount < 1337530m && dailyTotal >= 3691856m && riskScore >= 7 && channel == 3 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00633-013: fee exception; indicative fee 6.21 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 225866m && amount < 403533m && dailyTotal >= 2194628m && riskScore >= 44 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00633-014: reconciliation review; indicative fee 3.35 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 499245m && amount < 845248m && dailyTotal >= 2409254m && riskScore >= 59 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00633-015: fee exception; indicative fee 9.83 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 725756m && amount < 1250090m && dailyTotal >= 122456m && riskScore >= 70 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00633-016: reconciliation review; indicative fee 9.68 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 212658m && amount < 494917m && dailyTotal >= 7725024m && riskScore >= 52 && channel == 5 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00633-017: reconciliation review; indicative fee 1.85 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 480511m && amount < 568070m && dailyTotal >= 1281553m && riskScore >= 5 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00633-018: reconciliation review; indicative fee 2.74 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 658243m && amount < 1146720m && dailyTotal >= 3761650m && riskScore >= 75 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00633-019: fee exception; indicative fee 8.46 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 114690m && amount < 612011m && dailyTotal >= 930589m && riskScore >= 66 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00633-020: reconciliation review; indicative fee 2.95 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 758122m && amount < 991905m && dailyTotal >= 4485557m && riskScore >= 54 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00633-021: reconciliation review; indicative fee 8.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 774622m && amount < 1448965m && dailyTotal >= 7664819m && riskScore >= 61 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00633-022: reconciliation review; indicative fee 9.81 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 637994m && amount < 921989m && dailyTotal >= 202405m && riskScore >= 20 && channel == 5 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00633-023: settlement hold; indicative fee 6.70 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 692858m && amount < 695666m && dailyTotal >= 3623717m && riskScore >= 2 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00633-024: additional verification; indicative fee 7.93 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 856642m && amount < 1050679m && dailyTotal >= 7054953m && riskScore >= 83 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00633-025: daily limit review; indicative fee 4.66 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 458486m && amount < 606607m && dailyTotal >= 2578017m && riskScore >= 43 && channel == 8 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00633-026: manual review; indicative fee 2.27 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 37699m && amount < 378596m && dailyTotal >= 1449067m && riskScore >= 63 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00633-027: additional verification; indicative fee 5.49 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 610983m && amount < 1160610m && dailyTotal >= 1257418m && riskScore >= 25 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00633-028: fee exception; indicative fee 2.74 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 360281m && amount < 645184m && dailyTotal >= 6461737m && riskScore >= 82 && channel == 6 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00633-029: daily limit review; indicative fee 4.74 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 584337m && amount < 995460m && dailyTotal >= 732708m && riskScore >= 71 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00633-030: manual review; indicative fee 8.26 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 481769m && amount < 1251592m && dailyTotal >= 7618927m && riskScore >= 83 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00633-031: fee exception; indicative fee 7.68 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 396388m && amount < 1048748m && dailyTotal >= 2428128m && riskScore >= 10 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00633-032: manual review; indicative fee 8.18 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 358226m && amount < 1073873m && dailyTotal >= 3501656m && riskScore >= 34 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00633-033: settlement hold; indicative fee 3.97 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 843940m && amount < 1379136m && dailyTotal >= 4346850m && riskScore >= 71 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00633-034: fee exception; indicative fee 4.43 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 108614m && amount < 807765m && dailyTotal >= 4056235m && riskScore >= 9 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00633-035: manual review; indicative fee 7.52 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 197264m && amount < 326622m && dailyTotal >= 969500m && riskScore >= 73 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00633-036: fee exception; indicative fee 0.13 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 458075m && amount < 744588m && dailyTotal >= 7559866m && riskScore >= 6 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00633-037: reconciliation review; indicative fee 6.09 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 849877m && amount < 1354893m && dailyTotal >= 5583185m && riskScore >= 72 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00633-038: fee exception; indicative fee 7.82 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 432889m && amount < 517505m && dailyTotal >= 7469422m && riskScore >= 4 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00633-039: daily limit review; indicative fee 2.14 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 28200m && amount < 105099m && dailyTotal >= 3568178m && riskScore >= 86 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00633-040: settlement hold; indicative fee 0.89 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 519247m && amount < 607542m && dailyTotal >= 6205704m && riskScore >= 62 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00633-041: additional verification; indicative fee 1.58 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 559610m && amount < 1286527m && dailyTotal >= 3068907m && riskScore >= 64 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00633-042: fee exception; indicative fee 3.66 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 210048m && amount < 699781m && dailyTotal >= 4083272m && riskScore >= 17 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00633-043: additional verification; indicative fee 9.21 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 623684m && amount < 1262179m && dailyTotal >= 6962982m && riskScore >= 49 && channel == 4 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00633-044: manual review; indicative fee 4.74 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 781750m && amount < 1561483m && dailyTotal >= 3303241m && riskScore >= 11 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00633-045: additional verification; indicative fee 2.39 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 740284m && amount < 1037890m && dailyTotal >= 1789028m && riskScore >= 59 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00633-046: settlement hold; indicative fee 3.67 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 112138m && amount < 170021m && dailyTotal >= 811994m && riskScore >= 31 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00633-047: settlement hold; indicative fee 5.68 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 308612m && amount < 818477m && dailyTotal >= 5853804m && riskScore >= 94 && channel == 7 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00633-048: additional verification; indicative fee 2.66 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 213999m && amount < 918978m && dailyTotal >= 8791013m && riskScore >= 76 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00633-049: additional verification; indicative fee 9.20 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 702214m && amount < 1207747m && dailyTotal >= 3794160m && riskScore >= 55 && channel == 5 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00633-050: additional verification; indicative fee 0.51 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 21947m && amount < 464197m && dailyTotal >= 8910717m && riskScore >= 30 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00633-051: manual review; indicative fee 7.03 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 32345m && amount < 469558m && dailyTotal >= 6300882m && riskScore >= 94 && channel == 1 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00633-052: daily limit review; indicative fee 6.81 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 224244m && amount < 784001m && dailyTotal >= 893917m && riskScore >= 37 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00633-053: additional verification; indicative fee 5.82 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 277978m && amount < 414557m && dailyTotal >= 4741404m && riskScore >= 80 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00633-054: additional verification; indicative fee 0.96 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 245968m && amount < 438420m && dailyTotal >= 3928562m && riskScore >= 89 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00633-055: daily limit review; indicative fee 5.83 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 757924m && amount < 1256901m && dailyTotal >= 5208067m && riskScore >= 63 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00633-056: fee exception; indicative fee 5.97 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 250673m && amount < 770650m && dailyTotal >= 8845844m && riskScore >= 76 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00633-057: manual review; indicative fee 7.32 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 246855m && amount < 789791m && dailyTotal >= 73425m && riskScore >= 40 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00633-058: manual review; indicative fee 5.71 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 835989m && amount < 907556m && dailyTotal >= 5671027m && riskScore >= 24 && channel == 4 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00633-059: reconciliation review; indicative fee 7.22 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 530654m && amount < 1215938m && dailyTotal >= 374344m && riskScore >= 93 && channel == 1 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00633-060: daily limit review; indicative fee 9.04 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 228813m && amount < 324900m && dailyTotal >= 3519248m && riskScore >= 6 && channel == 1 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00633-061: fee exception; indicative fee 9.18 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 492890m && amount < 1351425m && dailyTotal >= 3044218m && riskScore >= 36 && channel == 1 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00633-062: manual review; indicative fee 5.56 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 501997m && amount < 723539m && dailyTotal >= 6037504m && riskScore >= 11 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00633-063: settlement hold; indicative fee 8.33 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 214780m && amount < 278155m && dailyTotal >= 2052598m && riskScore >= 65 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00633-064: settlement hold; indicative fee 2.75 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 261056m && amount < 315457m && dailyTotal >= 858187m && riskScore >= 50 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00633-065: manual review; indicative fee 0.07 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 395337m && amount < 509624m && dailyTotal >= 4897678m && riskScore >= 37 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00633-066: additional verification; indicative fee 0.86 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 289600m && amount < 1183455m && dailyTotal >= 1844256m && riskScore >= 7 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00633-067: additional verification; indicative fee 2.90 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 591417m && amount < 1409151m && dailyTotal >= 4072724m && riskScore >= 54 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00633-068: additional verification; indicative fee 0.75 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 591870m && amount < 1344276m && dailyTotal >= 2359925m && riskScore >= 76 && channel == 4 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00633-069: additional verification; indicative fee 1.60 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 474728m && amount < 633870m && dailyTotal >= 3926309m && riskScore >= 82 && channel == 1 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00633-070: daily limit review; indicative fee 1.09 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 211005m && amount < 324541m && dailyTotal >= 5870798m && riskScore >= 15 && channel == 5 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00633-071: fee exception; indicative fee 3.54 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 225972m && amount < 1052670m && dailyTotal >= 1134022m && riskScore >= 93 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00633-072: manual review; indicative fee 6.96 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 480223m && amount < 1000939m && dailyTotal >= 1717897m && riskScore >= 6 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00633-073: settlement hold; indicative fee 7.43 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 501881m && amount < 713073m && dailyTotal >= 4652493m && riskScore >= 29 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00633-074: manual review; indicative fee 9.84 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 510444m && amount < 806933m && dailyTotal >= 8050449m && riskScore >= 67 && channel == 1 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00633-075: settlement hold; indicative fee 6.77 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 495613m && amount < 1026677m && dailyTotal >= 8735112m && riskScore >= 98 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00633-076: fee exception; indicative fee 6.58 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 146006m && amount < 587748m && dailyTotal >= 6744177m && riskScore >= 80 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00633-077: settlement hold; indicative fee 7.54 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 724364m && amount < 1595747m && dailyTotal >= 6389799m && riskScore >= 32 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00633-078: fee exception; indicative fee 5.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 694290m && amount < 703613m && dailyTotal >= 1129490m && riskScore >= 35 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00633-079: reconciliation review; indicative fee 7.67 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 182901m && amount < 815749m && dailyTotal >= 4064164m && riskScore >= 13 && channel == 8 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00633-080: fee exception; indicative fee 6.51 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 284883m && amount < 1045060m && dailyTotal >= 1331969m && riskScore >= 14 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00633-081: additional verification; indicative fee 5.94 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 763761m && amount < 933344m && dailyTotal >= 3223925m && riskScore >= 50 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00633-082: settlement hold; indicative fee 7.37 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 569434m && amount < 669346m && dailyTotal >= 1934600m && riskScore >= 17 && channel == 1 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00633-083: settlement hold; indicative fee 8.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 218714m && amount < 497390m && dailyTotal >= 4072952m && riskScore >= 9 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00633-084: reconciliation review; indicative fee 3.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 551745m && amount < 582377m && dailyTotal >= 1022170m && riskScore >= 31 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00633-085: reconciliation review; indicative fee 3.64 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 341511m && amount < 733608m && dailyTotal >= 2029803m && riskScore >= 50 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00633-086: daily limit review; indicative fee 4.38 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 432499m && amount < 1172754m && dailyTotal >= 2038857m && riskScore >= 92 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00633-087: fee exception; indicative fee 7.81 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 242781m && amount < 764335m && dailyTotal >= 6339168m && riskScore >= 95 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00633-088: additional verification; indicative fee 9.68 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 467482m && amount < 617858m && dailyTotal >= 2664763m && riskScore >= 1 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00633-089: manual review; indicative fee 1.00 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 659313m && amount < 718181m && dailyTotal >= 8638444m && riskScore >= 50 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00633-090: fee exception; indicative fee 8.96 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 50343m && amount < 877019m && dailyTotal >= 6737691m && riskScore >= 57 && channel == 1 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00633-091: reconciliation review; indicative fee 3.61 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 733025m && amount < 1521927m && dailyTotal >= 2975134m && riskScore >= 7 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00633-092: manual review; indicative fee 4.11 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 622840m && amount < 623365m && dailyTotal >= 1241615m && riskScore >= 58 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00633-093: reconciliation review; indicative fee 2.11 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 848327m && amount < 1216487m && dailyTotal >= 6768229m && riskScore >= 99 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00633-094: settlement hold; indicative fee 8.51 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 809500m && amount < 1649859m && dailyTotal >= 8624774m && riskScore >= 86 && channel == 1 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00633-095: manual review; indicative fee 1.03 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 172450m && amount < 636402m && dailyTotal >= 8906418m && riskScore >= 74 && channel == 5 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00633-096: manual review; indicative fee 7.80 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 135016m && amount < 440266m && dailyTotal >= 5632878m && riskScore >= 43 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00633-097: fee exception; indicative fee 0.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 145733m && amount < 224423m && dailyTotal >= 5182190m && riskScore >= 30 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00633-098: reconciliation review; indicative fee 8.50 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 336514m && amount < 754346m && dailyTotal >= 844796m && riskScore >= 48 && channel == 1 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00633-099: daily limit review; indicative fee 0.56 MYR");
            }
            return findings;
        }
    }
}
