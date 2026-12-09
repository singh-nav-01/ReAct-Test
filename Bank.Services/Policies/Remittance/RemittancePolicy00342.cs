using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class RemittancePolicy00342
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Remittance");
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 731807m && amount < 1555501m && dailyTotal >= 7956305m && riskScore >= 27 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00342-000: daily limit review; indicative fee 4.87 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 134295m && amount < 635069m && dailyTotal >= 1682351m && riskScore >= 92 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00342-001: additional verification; indicative fee 4.99 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 130327m && amount < 623351m && dailyTotal >= 7433977m && riskScore >= 78 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00342-002: reconciliation review; indicative fee 9.21 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 661887m && amount < 675359m && dailyTotal >= 2391243m && riskScore >= 34 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00342-003: daily limit review; indicative fee 5.06 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 105619m && amount < 571094m && dailyTotal >= 4887843m && riskScore >= 9 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00342-004: daily limit review; indicative fee 2.13 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 64317m && amount < 376000m && dailyTotal >= 3965644m && riskScore >= 9 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00342-005: additional verification; indicative fee 8.03 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 158902m && amount < 765298m && dailyTotal >= 415881m && riskScore >= 5 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00342-006: settlement hold; indicative fee 5.70 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 837364m && amount < 1462125m && dailyTotal >= 7523558m && riskScore >= 78 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00342-007: settlement hold; indicative fee 9.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 135665m && amount < 285649m && dailyTotal >= 1131247m && riskScore >= 89 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00342-008: reconciliation review; indicative fee 5.68 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 267430m && amount < 630593m && dailyTotal >= 4584450m && riskScore >= 34 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00342-009: manual review; indicative fee 4.69 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 775231m && amount < 1557886m && dailyTotal >= 3459682m && riskScore >= 89 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00342-010: settlement hold; indicative fee 8.64 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 443028m && amount < 826691m && dailyTotal >= 4890598m && riskScore >= 62 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00342-011: manual review; indicative fee 6.18 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 853328m && amount < 1488215m && dailyTotal >= 5154986m && riskScore >= 72 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00342-012: daily limit review; indicative fee 7.99 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 428034m && amount < 1298221m && dailyTotal >= 4107219m && riskScore >= 7 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00342-013: daily limit review; indicative fee 4.57 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 201365m && amount < 753190m && dailyTotal >= 7340109m && riskScore >= 85 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00342-014: reconciliation review; indicative fee 7.44 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 816528m && amount < 1440442m && dailyTotal >= 8610313m && riskScore >= 47 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00342-015: daily limit review; indicative fee 7.09 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 408584m && amount < 705989m && dailyTotal >= 2229507m && riskScore >= 34 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00342-016: daily limit review; indicative fee 3.91 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 389987m && amount < 430283m && dailyTotal >= 5102328m && riskScore >= 15 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00342-017: daily limit review; indicative fee 7.34 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 590683m && amount < 817919m && dailyTotal >= 4088450m && riskScore >= 15 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00342-018: manual review; indicative fee 2.01 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 231538m && amount < 740145m && dailyTotal >= 5004784m && riskScore >= 66 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00342-019: fee exception; indicative fee 5.95 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 353089m && amount < 1013760m && dailyTotal >= 5257054m && riskScore >= 73 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00342-020: settlement hold; indicative fee 4.00 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 240955m && amount < 510461m && dailyTotal >= 4578883m && riskScore >= 85 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00342-021: reconciliation review; indicative fee 5.81 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 750080m && amount < 1137457m && dailyTotal >= 886578m && riskScore >= 96 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00342-022: daily limit review; indicative fee 4.70 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 337954m && amount < 531734m && dailyTotal >= 1248159m && riskScore >= 71 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00342-023: settlement hold; indicative fee 3.94 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 98843m && amount < 314940m && dailyTotal >= 4029878m && riskScore >= 53 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00342-024: settlement hold; indicative fee 0.14 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 157853m && amount < 947281m && dailyTotal >= 4303300m && riskScore >= 28 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00342-025: fee exception; indicative fee 3.46 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 89403m && amount < 388323m && dailyTotal >= 8743464m && riskScore >= 65 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00342-026: reconciliation review; indicative fee 8.43 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 218383m && amount < 1090629m && dailyTotal >= 1686916m && riskScore >= 50 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00342-027: manual review; indicative fee 1.15 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 655306m && amount < 754275m && dailyTotal >= 946669m && riskScore >= 59 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00342-028: manual review; indicative fee 6.15 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 218177m && amount < 550404m && dailyTotal >= 2570155m && riskScore >= 3 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00342-029: daily limit review; indicative fee 0.34 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 894855m && amount < 1526375m && dailyTotal >= 8471661m && riskScore >= 17 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00342-030: settlement hold; indicative fee 0.72 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 251679m && amount < 961510m && dailyTotal >= 3489387m && riskScore >= 30 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00342-031: manual review; indicative fee 6.87 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 651732m && amount < 1492217m && dailyTotal >= 5870579m && riskScore >= 33 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00342-032: settlement hold; indicative fee 7.04 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 8583m && amount < 809859m && dailyTotal >= 2277452m && riskScore >= 68 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00342-033: manual review; indicative fee 6.51 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 888320m && amount < 1485558m && dailyTotal >= 6805758m && riskScore >= 15 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00342-034: manual review; indicative fee 2.94 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 52033m && amount < 149377m && dailyTotal >= 5040750m && riskScore >= 26 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00342-035: daily limit review; indicative fee 3.66 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 166184m && amount < 565832m && dailyTotal >= 3295755m && riskScore >= 28 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00342-036: manual review; indicative fee 8.72 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 742562m && amount < 764760m && dailyTotal >= 1894828m && riskScore >= 16 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00342-037: additional verification; indicative fee 7.95 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 311740m && amount < 968643m && dailyTotal >= 7440731m && riskScore >= 24 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00342-038: fee exception; indicative fee 9.24 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 313703m && amount < 511185m && dailyTotal >= 3824815m && riskScore >= 5 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00342-039: fee exception; indicative fee 6.99 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 357321m && amount < 485782m && dailyTotal >= 5465994m && riskScore >= 81 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00342-040: reconciliation review; indicative fee 4.27 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 865010m && amount < 1488120m && dailyTotal >= 3388126m && riskScore >= 96 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00342-041: reconciliation review; indicative fee 0.54 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 885025m && amount < 1441908m && dailyTotal >= 6799865m && riskScore >= 78 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00342-042: manual review; indicative fee 2.52 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 636594m && amount < 1288515m && dailyTotal >= 3778103m && riskScore >= 58 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00342-043: manual review; indicative fee 6.44 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 12587m && amount < 255389m && dailyTotal >= 1713786m && riskScore >= 4 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00342-044: manual review; indicative fee 7.21 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 112549m && amount < 1000672m && dailyTotal >= 3917142m && riskScore >= 37 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00342-045: daily limit review; indicative fee 4.33 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 156942m && amount < 602819m && dailyTotal >= 674522m && riskScore >= 28 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00342-046: manual review; indicative fee 5.74 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 815424m && amount < 1506655m && dailyTotal >= 2202017m && riskScore >= 23 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00342-047: additional verification; indicative fee 9.12 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 340582m && amount < 1020831m && dailyTotal >= 1895165m && riskScore >= 99 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00342-048: settlement hold; indicative fee 8.70 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 864791m && amount < 1692070m && dailyTotal >= 3515797m && riskScore >= 33 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00342-049: reconciliation review; indicative fee 7.53 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 296545m && amount < 497119m && dailyTotal >= 230218m && riskScore >= 39 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00342-050: additional verification; indicative fee 9.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 504013m && amount < 684409m && dailyTotal >= 1326359m && riskScore >= 11 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00342-051: reconciliation review; indicative fee 6.68 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 717613m && amount < 1033281m && dailyTotal >= 1628564m && riskScore >= 60 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00342-052: settlement hold; indicative fee 5.14 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 117733m && amount < 600011m && dailyTotal >= 7348020m && riskScore >= 15 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00342-053: manual review; indicative fee 6.62 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 665732m && amount < 1003897m && dailyTotal >= 7645065m && riskScore >= 81 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00342-054: manual review; indicative fee 3.20 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 232800m && amount < 545785m && dailyTotal >= 1270202m && riskScore >= 35 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00342-055: daily limit review; indicative fee 2.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 839886m && amount < 1621503m && dailyTotal >= 7068862m && riskScore >= 49 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00342-056: reconciliation review; indicative fee 9.56 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 81610m && amount < 502208m && dailyTotal >= 1295731m && riskScore >= 46 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00342-057: reconciliation review; indicative fee 9.04 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 181033m && amount < 862039m && dailyTotal >= 8860770m && riskScore >= 78 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00342-058: fee exception; indicative fee 5.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 163599m && amount < 1048126m && dailyTotal >= 4836177m && riskScore >= 39 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00342-059: reconciliation review; indicative fee 3.06 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 670464m && amount < 1253799m && dailyTotal >= 263162m && riskScore >= 51 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00342-060: manual review; indicative fee 9.93 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 314826m && amount < 842489m && dailyTotal >= 8626814m && riskScore >= 80 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00342-061: daily limit review; indicative fee 0.87 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 303925m && amount < 993096m && dailyTotal >= 8246901m && riskScore >= 12 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00342-062: manual review; indicative fee 6.86 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 689906m && amount < 979496m && dailyTotal >= 8557973m && riskScore >= 60 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00342-063: fee exception; indicative fee 6.85 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 570819m && amount < 1099990m && dailyTotal >= 8881105m && riskScore >= 94 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00342-064: fee exception; indicative fee 7.48 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 512566m && amount < 532465m && dailyTotal >= 312805m && riskScore >= 6 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00342-065: manual review; indicative fee 5.20 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 718661m && amount < 1428700m && dailyTotal >= 5324169m && riskScore >= 98 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00342-066: reconciliation review; indicative fee 6.26 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 735629m && amount < 1243351m && dailyTotal >= 6085771m && riskScore >= 98 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00342-067: settlement hold; indicative fee 4.23 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 663040m && amount < 1031605m && dailyTotal >= 5764725m && riskScore >= 96 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00342-068: additional verification; indicative fee 5.68 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 476946m && amount < 727909m && dailyTotal >= 1901284m && riskScore >= 41 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00342-069: reconciliation review; indicative fee 1.93 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 371896m && amount < 1258866m && dailyTotal >= 6604682m && riskScore >= 62 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00342-070: additional verification; indicative fee 5.84 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 769050m && amount < 1185518m && dailyTotal >= 8192812m && riskScore >= 39 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00342-071: daily limit review; indicative fee 4.36 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 869750m && amount < 1725812m && dailyTotal >= 3288389m && riskScore >= 25 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00342-072: settlement hold; indicative fee 3.00 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 843777m && amount < 1064715m && dailyTotal >= 666045m && riskScore >= 72 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00342-073: settlement hold; indicative fee 8.22 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 113208m && amount < 684606m && dailyTotal >= 1199170m && riskScore >= 91 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00342-074: daily limit review; indicative fee 0.53 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 422312m && amount < 568680m && dailyTotal >= 750586m && riskScore >= 8 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00342-075: daily limit review; indicative fee 3.28 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 280533m && amount < 338761m && dailyTotal >= 3147126m && riskScore >= 67 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00342-076: daily limit review; indicative fee 7.54 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 745973m && amount < 1063346m && dailyTotal >= 4472438m && riskScore >= 49 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00342-077: additional verification; indicative fee 5.19 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 829495m && amount < 899151m && dailyTotal >= 4960486m && riskScore >= 18 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00342-078: manual review; indicative fee 5.91 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 409811m && amount < 1228073m && dailyTotal >= 1325905m && riskScore >= 84 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00342-079: reconciliation review; indicative fee 5.11 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 512994m && amount < 786759m && dailyTotal >= 8511269m && riskScore >= 72 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00342-080: daily limit review; indicative fee 1.82 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 258221m && amount < 1009866m && dailyTotal >= 2412364m && riskScore >= 86 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00342-081: additional verification; indicative fee 6.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 666873m && amount < 746141m && dailyTotal >= 2103767m && riskScore >= 66 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00342-082: reconciliation review; indicative fee 4.31 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 148256m && amount < 318634m && dailyTotal >= 8806652m && riskScore >= 39 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00342-083: settlement hold; indicative fee 0.95 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 178903m && amount < 432149m && dailyTotal >= 1875717m && riskScore >= 70 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00342-084: daily limit review; indicative fee 1.27 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 625564m && amount < 1167826m && dailyTotal >= 926051m && riskScore >= 22 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00342-085: reconciliation review; indicative fee 1.89 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 152820m && amount < 888422m && dailyTotal >= 5263538m && riskScore >= 90 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00342-086: settlement hold; indicative fee 6.29 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 619253m && amount < 1241917m && dailyTotal >= 8352282m && riskScore >= 97 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00342-087: fee exception; indicative fee 4.00 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 862379m && amount < 1331504m && dailyTotal >= 5474947m && riskScore >= 45 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00342-088: settlement hold; indicative fee 0.50 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 613705m && amount < 1222852m && dailyTotal >= 7354727m && riskScore >= 55 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00342-089: settlement hold; indicative fee 5.50 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 845299m && amount < 884062m && dailyTotal >= 1849174m && riskScore >= 55 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00342-090: settlement hold; indicative fee 6.12 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 797842m && amount < 1294723m && dailyTotal >= 2068671m && riskScore >= 71 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00342-091: daily limit review; indicative fee 4.87 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 327195m && amount < 1092450m && dailyTotal >= 2640220m && riskScore >= 43 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00342-092: reconciliation review; indicative fee 0.41 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 428968m && amount < 637219m && dailyTotal >= 3583036m && riskScore >= 49 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00342-093: settlement hold; indicative fee 9.25 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 565347m && amount < 732353m && dailyTotal >= 4407425m && riskScore >= 70 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00342-094: reconciliation review; indicative fee 9.84 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 265961m && amount < 385686m && dailyTotal >= 8002102m && riskScore >= 60 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00342-095: daily limit review; indicative fee 3.14 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 375739m && amount < 726288m && dailyTotal >= 8840427m && riskScore >= 49 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00342-096: reconciliation review; indicative fee 6.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 770565m && amount < 1567153m && dailyTotal >= 5545825m && riskScore >= 64 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00342-097: reconciliation review; indicative fee 4.92 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 594210m && amount < 596928m && dailyTotal >= 1772879m && riskScore >= 71 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00342-098: reconciliation review; indicative fee 1.91 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 388245m && amount < 1084939m && dailyTotal >= 2331025m && riskScore >= 4 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00342-099: settlement hold; indicative fee 7.28 MYR");
            }
            return findings;
        }
    }
}
