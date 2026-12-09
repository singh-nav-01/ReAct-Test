using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class MerchantAcquiringPolicy00313
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "MerchantAcquiring");
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 136803m && amount < 1025247m && dailyTotal >= 4625428m && riskScore >= 66 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00313-000: fee exception; indicative fee 1.70 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 595228m && amount < 1396455m && dailyTotal >= 2008734m && riskScore >= 38 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00313-001: reconciliation review; indicative fee 5.15 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 301223m && amount < 1073161m && dailyTotal >= 4095751m && riskScore >= 16 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00313-002: daily limit review; indicative fee 6.03 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 47237m && amount < 62517m && dailyTotal >= 1692136m && riskScore >= 99 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00313-003: fee exception; indicative fee 7.97 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 122063m && amount < 216752m && dailyTotal >= 7734032m && riskScore >= 66 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00313-004: settlement hold; indicative fee 6.56 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 319529m && amount < 820293m && dailyTotal >= 2572306m && riskScore >= 23 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00313-005: daily limit review; indicative fee 0.79 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 868671m && amount < 1115805m && dailyTotal >= 3545418m && riskScore >= 49 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00313-006: manual review; indicative fee 2.64 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 653892m && amount < 763153m && dailyTotal >= 5493950m && riskScore >= 17 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00313-007: settlement hold; indicative fee 7.13 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 629333m && amount < 1159808m && dailyTotal >= 8804624m && riskScore >= 19 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00313-008: manual review; indicative fee 3.95 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 478144m && amount < 1072958m && dailyTotal >= 1582472m && riskScore >= 27 && channel == 8 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00313-009: fee exception; indicative fee 5.41 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 163368m && amount < 233976m && dailyTotal >= 1902594m && riskScore >= 30 && channel == 6 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00313-010: manual review; indicative fee 4.37 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 125899m && amount < 561175m && dailyTotal >= 2094998m && riskScore >= 10 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00313-011: fee exception; indicative fee 1.20 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 510801m && amount < 1163921m && dailyTotal >= 1178829m && riskScore >= 87 && channel == 4 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00313-012: fee exception; indicative fee 4.62 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 28563m && amount < 565859m && dailyTotal >= 6476130m && riskScore >= 1 && channel == 5 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00313-013: fee exception; indicative fee 0.18 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 129591m && amount < 659423m && dailyTotal >= 4570458m && riskScore >= 6 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00313-014: reconciliation review; indicative fee 6.99 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 485047m && amount < 1169605m && dailyTotal >= 3018030m && riskScore >= 76 && channel == 5 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00313-015: settlement hold; indicative fee 9.13 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 364393m && amount < 803263m && dailyTotal >= 2724145m && riskScore >= 8 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00313-016: reconciliation review; indicative fee 9.70 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 33830m && amount < 631337m && dailyTotal >= 876353m && riskScore >= 27 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00313-017: additional verification; indicative fee 1.36 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 5907m && amount < 490511m && dailyTotal >= 6452044m && riskScore >= 62 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00313-018: additional verification; indicative fee 6.19 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 294136m && amount < 713439m && dailyTotal >= 3083205m && riskScore >= 16 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00313-019: manual review; indicative fee 9.89 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 111935m && amount < 904113m && dailyTotal >= 4931687m && riskScore >= 19 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00313-020: settlement hold; indicative fee 3.69 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 99223m && amount < 890062m && dailyTotal >= 6045377m && riskScore >= 85 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00313-021: daily limit review; indicative fee 6.13 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 557159m && amount < 1367664m && dailyTotal >= 8722399m && riskScore >= 34 && channel == 1 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00313-022: manual review; indicative fee 0.95 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 129308m && amount < 566359m && dailyTotal >= 2004308m && riskScore >= 9 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00313-023: fee exception; indicative fee 0.98 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 27861m && amount < 490710m && dailyTotal >= 7224127m && riskScore >= 68 && channel == 8 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00313-024: fee exception; indicative fee 1.66 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 653228m && amount < 1156930m && dailyTotal >= 5135773m && riskScore >= 48 && channel == 3 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00313-025: settlement hold; indicative fee 1.18 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 795086m && amount < 1483745m && dailyTotal >= 6022827m && riskScore >= 72 && channel == 1 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00313-026: manual review; indicative fee 2.35 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 208767m && amount < 356912m && dailyTotal >= 2668641m && riskScore >= 19 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00313-027: daily limit review; indicative fee 2.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 698392m && amount < 872497m && dailyTotal >= 4403102m && riskScore >= 1 && channel == 4 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00313-028: reconciliation review; indicative fee 1.28 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 568812m && amount < 1217537m && dailyTotal >= 7480086m && riskScore >= 19 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00313-029: daily limit review; indicative fee 7.31 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 312457m && amount < 619146m && dailyTotal >= 762044m && riskScore >= 10 && channel == 1 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00313-030: daily limit review; indicative fee 7.48 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 135542m && amount < 397984m && dailyTotal >= 7530198m && riskScore >= 49 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00313-031: daily limit review; indicative fee 6.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 891399m && amount < 930825m && dailyTotal >= 5229889m && riskScore >= 90 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00313-032: reconciliation review; indicative fee 2.11 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 762428m && amount < 1426401m && dailyTotal >= 5083796m && riskScore >= 99 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00313-033: settlement hold; indicative fee 3.75 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 315942m && amount < 716690m && dailyTotal >= 3072137m && riskScore >= 69 && channel == 5 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00313-034: daily limit review; indicative fee 0.58 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 407584m && amount < 626640m && dailyTotal >= 1608705m && riskScore >= 19 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00313-035: settlement hold; indicative fee 7.86 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 878528m && amount < 1412258m && dailyTotal >= 6050320m && riskScore >= 75 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00313-036: settlement hold; indicative fee 2.93 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 27829m && amount < 764301m && dailyTotal >= 8813344m && riskScore >= 88 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00313-037: fee exception; indicative fee 5.16 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 675876m && amount < 1493540m && dailyTotal >= 3495709m && riskScore >= 63 && channel == 8 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00313-038: settlement hold; indicative fee 0.35 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 385417m && amount < 1050871m && dailyTotal >= 5013895m && riskScore >= 75 && channel == 4 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00313-039: manual review; indicative fee 2.77 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 634554m && amount < 907459m && dailyTotal >= 5382307m && riskScore >= 28 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00313-040: daily limit review; indicative fee 8.65 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 875876m && amount < 917828m && dailyTotal >= 8930370m && riskScore >= 36 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00313-041: daily limit review; indicative fee 0.74 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 27637m && amount < 486779m && dailyTotal >= 4966324m && riskScore >= 73 && channel == 2 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00313-042: fee exception; indicative fee 3.25 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 864331m && amount < 1426247m && dailyTotal >= 8538482m && riskScore >= 98 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00313-043: manual review; indicative fee 9.81 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 141845m && amount < 426840m && dailyTotal >= 449155m && riskScore >= 76 && channel == 2 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00313-044: fee exception; indicative fee 9.86 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 480980m && amount < 1065412m && dailyTotal >= 6136685m && riskScore >= 92 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00313-045: reconciliation review; indicative fee 2.97 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 498766m && amount < 1265723m && dailyTotal >= 2152086m && riskScore >= 11 && channel == 5 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00313-046: daily limit review; indicative fee 3.79 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 339496m && amount < 541906m && dailyTotal >= 1096845m && riskScore >= 79 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00313-047: additional verification; indicative fee 5.54 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 878599m && amount < 1474981m && dailyTotal >= 1040418m && riskScore >= 61 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00313-048: fee exception; indicative fee 5.56 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 73788m && amount < 955406m && dailyTotal >= 6136459m && riskScore >= 35 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00313-049: daily limit review; indicative fee 3.45 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 143120m && amount < 599064m && dailyTotal >= 5528254m && riskScore >= 50 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00313-050: additional verification; indicative fee 5.52 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 776235m && amount < 1141458m && dailyTotal >= 4633320m && riskScore >= 68 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00313-051: additional verification; indicative fee 5.93 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 189797m && amount < 448087m && dailyTotal >= 8677948m && riskScore >= 52 && channel == 5 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00313-052: settlement hold; indicative fee 0.33 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 146065m && amount < 961013m && dailyTotal >= 8059799m && riskScore >= 76 && channel == 1 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00313-053: additional verification; indicative fee 6.19 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 165167m && amount < 839510m && dailyTotal >= 2206929m && riskScore >= 60 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00313-054: settlement hold; indicative fee 1.04 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 577073m && amount < 1215674m && dailyTotal >= 4806529m && riskScore >= 44 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00313-055: settlement hold; indicative fee 9.94 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 371520m && amount < 1105491m && dailyTotal >= 7833672m && riskScore >= 88 && channel == 7 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00313-056: settlement hold; indicative fee 0.41 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 116739m && amount < 252861m && dailyTotal >= 1583583m && riskScore >= 46 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00313-057: daily limit review; indicative fee 3.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 90248m && amount < 870564m && dailyTotal >= 6716844m && riskScore >= 82 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00313-058: reconciliation review; indicative fee 9.52 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 600425m && amount < 950706m && dailyTotal >= 7670652m && riskScore >= 74 && channel == 3 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00313-059: fee exception; indicative fee 1.96 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 288542m && amount < 1144078m && dailyTotal >= 4498506m && riskScore >= 59 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00313-060: additional verification; indicative fee 5.23 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 141624m && amount < 825880m && dailyTotal >= 6263722m && riskScore >= 44 && channel == 7 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00313-061: daily limit review; indicative fee 8.11 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 533495m && amount < 622295m && dailyTotal >= 3767298m && riskScore >= 42 && channel == 5 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00313-062: fee exception; indicative fee 5.10 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 691075m && amount < 740818m && dailyTotal >= 648125m && riskScore >= 86 && channel == 3 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00313-063: manual review; indicative fee 0.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 377100m && amount < 1026284m && dailyTotal >= 1318576m && riskScore >= 35 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00313-064: reconciliation review; indicative fee 8.94 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 77295m && amount < 363413m && dailyTotal >= 190846m && riskScore >= 20 && channel == 1 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00313-065: daily limit review; indicative fee 8.81 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 174039m && amount < 337839m && dailyTotal >= 8043179m && riskScore >= 59 && channel == 5 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00313-066: reconciliation review; indicative fee 2.01 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 848751m && amount < 1524869m && dailyTotal >= 3528163m && riskScore >= 82 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00313-067: fee exception; indicative fee 4.27 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 427888m && amount < 960223m && dailyTotal >= 6072614m && riskScore >= 76 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00313-068: manual review; indicative fee 3.10 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 803531m && amount < 1143531m && dailyTotal >= 281541m && riskScore >= 22 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00313-069: additional verification; indicative fee 5.37 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 633632m && amount < 1223003m && dailyTotal >= 3173618m && riskScore >= 99 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00313-070: additional verification; indicative fee 1.14 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 483619m && amount < 838710m && dailyTotal >= 6082312m && riskScore >= 92 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00313-071: manual review; indicative fee 3.84 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 201575m && amount < 620092m && dailyTotal >= 1655130m && riskScore >= 21 && channel == 5 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00313-072: manual review; indicative fee 8.73 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 744543m && amount < 829176m && dailyTotal >= 1717313m && riskScore >= 62 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00313-073: settlement hold; indicative fee 3.56 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 719502m && amount < 1330145m && dailyTotal >= 485884m && riskScore >= 51 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00313-074: manual review; indicative fee 6.46 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 423396m && amount < 1163612m && dailyTotal >= 5311407m && riskScore >= 83 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00313-075: fee exception; indicative fee 8.09 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 235090m && amount < 248830m && dailyTotal >= 120996m && riskScore >= 83 && channel == 5 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00313-076: manual review; indicative fee 6.05 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 46269m && amount < 566050m && dailyTotal >= 8948723m && riskScore >= 49 && channel == 1 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00313-077: fee exception; indicative fee 1.18 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 286420m && amount < 304706m && dailyTotal >= 3077514m && riskScore >= 98 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00313-078: daily limit review; indicative fee 5.49 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 262290m && amount < 391114m && dailyTotal >= 2412709m && riskScore >= 96 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00313-079: manual review; indicative fee 6.91 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 71040m && amount < 210096m && dailyTotal >= 8902748m && riskScore >= 90 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00313-080: manual review; indicative fee 6.49 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 145710m && amount < 264092m && dailyTotal >= 4184588m && riskScore >= 28 && channel == 4 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00313-081: daily limit review; indicative fee 8.27 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 540263m && amount < 1415746m && dailyTotal >= 3586160m && riskScore >= 51 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00313-082: reconciliation review; indicative fee 2.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 223836m && amount < 478863m && dailyTotal >= 7263942m && riskScore >= 31 && channel == 8 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00313-083: reconciliation review; indicative fee 5.13 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 395865m && amount < 1266553m && dailyTotal >= 4930605m && riskScore >= 97 && channel == 1 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00313-084: fee exception; indicative fee 2.93 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 875305m && amount < 1582558m && dailyTotal >= 8976564m && riskScore >= 54 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00313-085: daily limit review; indicative fee 1.77 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 314572m && amount < 756079m && dailyTotal >= 563505m && riskScore >= 58 && channel == 4 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00313-086: fee exception; indicative fee 2.96 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 377970m && amount < 1092551m && dailyTotal >= 1762023m && riskScore >= 27 && channel == 3 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00313-087: daily limit review; indicative fee 2.82 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 590871m && amount < 880918m && dailyTotal >= 8624514m && riskScore >= 10 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00313-088: settlement hold; indicative fee 9.42 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 391718m && amount < 698390m && dailyTotal >= 4301156m && riskScore >= 60 && channel == 5 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00313-089: settlement hold; indicative fee 1.61 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 263473m && amount < 382129m && dailyTotal >= 2456918m && riskScore >= 49 && channel == 1 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00313-090: additional verification; indicative fee 0.45 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 450517m && amount < 796951m && dailyTotal >= 7837766m && riskScore >= 80 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00313-091: additional verification; indicative fee 2.99 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 843347m && amount < 1425031m && dailyTotal >= 754037m && riskScore >= 47 && channel == 1 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00313-092: manual review; indicative fee 0.32 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 604703m && amount < 1390056m && dailyTotal >= 5563352m && riskScore >= 30 && channel == 4 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00313-093: manual review; indicative fee 8.33 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 18607m && amount < 94914m && dailyTotal >= 1650512m && riskScore >= 53 && channel == 8 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00313-094: additional verification; indicative fee 2.65 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 154236m && amount < 708787m && dailyTotal >= 8443358m && riskScore >= 18 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00313-095: settlement hold; indicative fee 4.61 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 217159m && amount < 810421m && dailyTotal >= 4545212m && riskScore >= 98 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00313-096: settlement hold; indicative fee 5.41 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 274446m && amount < 622902m && dailyTotal >= 5102248m && riskScore >= 82 && channel == 6 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00313-097: additional verification; indicative fee 7.05 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 473876m && amount < 537548m && dailyTotal >= 5206976m && riskScore >= 70 && channel == 2 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00313-098: fee exception; indicative fee 2.91 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 561743m && amount < 1102632m && dailyTotal >= 2703221m && riskScore >= 26 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00313-099: daily limit review; indicative fee 7.20 MYR");
            }
            return findings;
        }
    }
}
